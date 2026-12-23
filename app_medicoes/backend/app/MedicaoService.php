<?php
/**
 * Serviço de Negócio do App Android de Medições Tecnocril.
 *
 * Regras 100% alinhadas com FrmMedicoes.cs, MedicaoRepository.cs e FechamentoObraRepository.cs:
 *  - Fórmula de área: se Faixa == 'S' -> ROUND(Altura * X, 4); senão -> ROUND(Comp * Altura * X, 4).
 *  - Suporte a valores negativos (desconto de vãos/portas/janelas).
 *  - Resumo automático por produto: QuantM2, Acumulado (anterior + atual), Previsão, Saldo = Acumulado - Previsao.
 *  - Proteção contra edição/exclusão de medições com status FATURADA.
 *  - Atualização automática do Fechamento de Obra (`obra_fechamentos`) ao salvar/excluir medições de obras.
 *  - Medições de Propostas (Orçamento) com memorial salvo em `app_proposta_medicoes`/`app_proposta_medicao_itens`
 *    e opção de aplicar diretamente as metragens (m²) em `com_proposta_itens` + `com_propostas.valorbruto`.
 */

declare(strict_types=1);

final class MedicaoService
{
    private PDO $pdo;

    public function __construct(PDO $pdo)
    {
        $this->pdo = $pdo;
    }

    public static function calcularTotalM2(float $comp, float $altura, float $x, string $faixa): float
    {
        $ehFaixa = strtoupper(trim($faixa)) === 'S';
        $total = $ehFaixa ? ($altura * $x) : ($comp * $altura * $x);
        return round($total, 4);
    }

    /**
     * Cria as tabelas auxiliares de memorial de medição para Propostas (Orçamento),
     * sem alterar nenhuma tabela legada do ERP.
     */
    public function garantirTabelasPropostaMedicao(): void
    {
        $this->pdo->exec("
            CREATE TABLE IF NOT EXISTS app_proposta_medicoes (
                codigo INT NOT NULL AUTO_INCREMENT,
                codproposta INT NOT NULL,
                propn VARCHAR(30) NULL,
                data DATE NOT NULL,
                mednumero INT NOT NULL DEFAULT 1,
                tipo VARCHAR(2) NOT NULL DEFAULT 'O',
                quantm2total DECIMAL(15,4) NOT NULL DEFAULT 0,
                obs TEXT NULL,
                aplicada_proposta TINYINT(1) NOT NULL DEFAULT 0,
                aplicada_em DATETIME NULL,
                usuario VARCHAR(60) NULL,
                atualizado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                PRIMARY KEY (codigo),
                KEY idx_app_prop_med_prop (codproposta)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
        ");

        $this->pdo->exec("
            CREATE TABLE IF NOT EXISTS app_proposta_medicao_itens (
                codigo INT NOT NULL AUTO_INCREMENT,
                codmed INT NOT NULL,
                codproposta INT NOT NULL,
                codproduto INT NULL,
                nomeproduto VARCHAR(150) NOT NULL DEFAULT '',
                cor VARCHAR(100) NOT NULL DEFAULT '',
                faixa VARCHAR(2) NOT NULL DEFAULT 'N',
                local VARCHAR(120) NOT NULL DEFAULT '',
                comp DECIMAL(15,4) NOT NULL DEFAULT 0,
                altura DECIMAL(15,4) NOT NULL DEFAULT 0,
                x DECIMAL(15,4) NOT NULL DEFAULT 1,
                totalm2 DECIMAL(15,4) NOT NULL DEFAULT 0,
                obs VARCHAR(255) NULL,
                PRIMARY KEY (codigo),
                KEY idx_app_prop_med_it_med (codmed)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
        ");
    }

    // =========================================================================
    // 1. DASHBOARD DE EVOLUÇÃO DAS OBRAS
    // =========================================================================
    public function getDashboard(string $status = 'ANDAMENTO', string $busca = ''): array
    {
        $this->garantirTabelasPropostaMedicao();

        $st = strtoupper(trim($status));
        if (!in_array($st, ['ANDAMENTO', 'PARADA', 'FECHADA', 'TODAS'], true)) {
            $st = 'ANDAMENTO';
        }
        $q = trim($busca);
        $qLike = '%' . $q . '%';

        // Lista obras do Fechamento de Obra com métricas reais (compatível com ONLY_FULL_GROUP_BY)
        $stmt = $this->pdo->prepare("
            SELECT
                o.codigo,
                COALESCE(o.obra, '') AS obra,
                COALESCE(o.endereco, '') AS endereco,
                o.datainicio,
                o.datatermino,
                UPPER(COALESCE(NULLIF(TRIM(o.posicao), ''), 'ANDAMENTO')) AS posicao,
                COALESCE(o.previsao, 0) AS previsao_salva,
                COALESCE(o.metragemfinal, 0) AS metragem_salva,
                COALESCE(o.porcmedido, 0) AS porcmedido_salva,
                COALESCE(o.consumomat, 0) AS consumomat,
                COALESCE(o.kgrm2, 0) AS kgrm2,
                COALESCE(o.prodm2dia, 0) AS prodm2dia,
                COALESCE(o.valortotalprevisto, 0) AS valor_previsto,
                COALESCE((
                    SELECT GROUP_CONCAT(DISTINCT COALESCE(NULLIF(fp.nproposta, ''), p.propn) SEPARATOR ', ')
                    FROM obra_fechamento_propostas fp
                    LEFT JOIN com_pedidos p ON p.codigo = fp.codprop
                    WHERE fp.codfechaobra = o.codigo
                ), '') AS propostas_texto,
                (
                    SELECT MIN(fp.codprop)
                    FROM obra_fechamento_propostas fp
                    WHERE fp.codfechaobra = o.codigo
                ) AS codprop_principal,
                COALESCE((
                    SELECT SUM(COALESCE(pi.metros, 0))
                    FROM obra_fechamento_propostas fp
                    INNER JOIN com_pedido_itens pi ON pi.codproposta = fp.codprop
                    WHERE fp.codfechaobra = o.codigo
                ), 0) AS previsao_real,
                COALESCE((
                    SELECT SUM(COALESCE(r.quantm2, 0))
                    FROM obra_fechamento_propostas fp
                    INNER JOIN obra_medicoes m ON m.codproposta = fp.codprop AND COALESCE(m.origem_arquivo, 0) = 0
                    INNER JOIN obra_medicao_resumos r ON r.codmed = m.codigo
                    WHERE fp.codfechaobra = o.codigo
                ), 0) AS medido_real,
                COALESCE((
                    SELECT COUNT(DISTINCT m.codigo)
                    FROM obra_fechamento_propostas fp
                    INNER JOIN obra_medicoes m ON m.codproposta = fp.codprop AND COALESCE(m.origem_arquivo, 0) = 0
                    WHERE fp.codfechaobra = o.codigo
                ), 0) AS qtd_medicoes,
                (
                    SELECT MAX(m.data)
                    FROM obra_fechamento_propostas fp
                    INNER JOIN obra_medicoes m ON m.codproposta = fp.codprop AND COALESCE(m.origem_arquivo, 0) = 0
                    WHERE fp.codfechaobra = o.codigo
                ) AS ultima_medicao
            FROM obra_fechamentos o
            WHERE COALESCE(o.origem_arquivo, 0) = 0
              AND (:st = 'TODAS' OR UPPER(COALESCE(NULLIF(TRIM(o.posicao), ''), 'ANDAMENTO')) = :st2)
              AND (:q = '' OR o.obra LIKE :ql1 OR o.endereco LIKE :ql2 OR CAST(o.codigo AS CHAR) = :q2)
            ORDER BY
                CASE UPPER(COALESCE(NULLIF(TRIM(o.posicao), ''), 'ANDAMENTO'))
                    WHEN 'ANDAMENTO' THEN 0
                    WHEN 'PARADA' THEN 1
                    ELSE 2
                END,
                ultima_medicao DESC,
                o.codigo DESC
            LIMIT 120
        ");
        $stmt->execute([
            ':st' => $st,
            ':st2' => $st,
            ':q' => $q,
            ':ql1' => $qLike,
            ':ql2' => $qLike,
            ':q2' => $q,
        ]);
        $rawObras = $stmt->fetchAll();

        $obras = [];
        $totPrev = 0.0;
        $totMed = 0.0;
        $qtdAndamento = 0;
        $qtdAcimaPrevisto = 0;

        foreach ($rawObras as $r) {
            $prev = (float)$r['previsao_real'] > 0 ? (float)$r['previsao_real'] : (float)$r['previsao_salva'];
            $med = (float)$r['medido_real'] > 0 ? (float)$r['medido_real'] : (float)$r['metragem_salva'];
            $pct = $prev > 0 ? round(($med * 100.0) / $prev, 1) : (float)$r['porcmedido_salva'];
            $saldo = round($med - $prev, 2);

            if ($r['posicao'] === 'ANDAMENTO') {
                $qtdAndamento++;
                $totPrev += $prev;
                $totMed += $med;
                if ($prev > 0 && $pct > 105.0) {
                    $qtdAcimaPrevisto++;
                }
            }

            $obras[] = [
                'codigo' => (int)$r['codigo'],
                'obra' => $r['obra'],
                'endereco' => $r['endereco'],
                'posicao' => $r['posicao'],
                'datainicio' => $r['datainicio'],
                'datatermino' => $r['datatermino'],
                'propostas_texto' => $r['propostas_texto'],
                'codprop_principal' => $r['codprop_principal'] !== null ? (int)$r['codprop_principal'] : null,
                'previsao_m2' => round($prev, 2),
                'medido_m2' => round($med, 2),
                'saldo_m2' => $saldo,
                'porc_medido' => $pct,
                'kgrm2' => round((float)$r['kgrm2'], 2),
                'prodm2dia' => round((float)$r['prodm2dia'], 2),
                'qtd_medicoes' => (int)$r['qtd_medicoes'],
                'ultima_medicao' => $r['ultima_medicao'],
            ];
        }

        // KPIs globais independentes do filtro
        $kpiRow = $this->pdo->query("
            SELECT
                (SELECT COUNT(*) FROM obra_fechamentos WHERE COALESCE(origem_arquivo,0)=0 AND UPPER(COALESCE(NULLIF(TRIM(posicao),''),'ANDAMENTO'))='ANDAMENTO') AS obras_andamento,
                (SELECT COUNT(*) FROM com_propostas WHERE COALESCE(origem_arquivo,0)=0 AND UPPER(COALESCE(NULLIF(TRIM(fechado),''),'NA'))='NA') AS propostas_abertas,
                (SELECT COUNT(*) FROM obra_medicoes WHERE COALESCE(origem_arquivo,0)=0 AND data >= DATE_SUB(CURDATE(), INTERVAL 30 DAY)) AS medicoes_30d,
                (SELECT COUNT(*) FROM app_proposta_medicoes) AS medicoes_propostas_app
        ")->fetch();

        // Últimas 10 medições de obras
        $recentes = $this->pdo->query("
            SELECT m.codigo, m.data, m.mednumero, m.fatparfinal,
                   COALESCE(m.quantm2total, 0) AS quantm2total,
                   COALESCE(m.faturada, 'NÃO FATURADA') AS faturada,
                   m.codproposta,
                   COALESCE(p.propn, '') AS propn,
                   COALESCE(p.obra, '') AS obra,
                   COALESCE(p.razaosocial, '') AS cliente
            FROM obra_medicoes m
            LEFT JOIN com_pedidos p ON p.codigo = m.codproposta
            WHERE COALESCE(m.origem_arquivo, 0) = 0
            ORDER BY m.data DESC, m.codigo DESC
            LIMIT 10
        ")->fetchAll();

        // Gráfico: Top 8 obras com maior previsão em andamento (ou no filtro)
        $chartObras = array_slice(array_values(array_filter($obras, static fn($o) => $o['previsao_m2'] > 0 || $o['medido_m2'] > 0)), 0, 8);

        $pctGeral = $totPrev > 0 ? round(($totMed * 100.0) / $totPrev, 1) : 0.0;

        return [
            'kpis' => [
                'obras_andamento' => (int)($kpiRow['obras_andamento'] ?? $qtdAndamento),
                'propostas_abertas' => (int)($kpiRow['propostas_abertas'] ?? 0),
                'medicoes_30d' => (int)($kpiRow['medicoes_30d'] ?? 0),
                'medicoes_propostas_app' => (int)($kpiRow['medicoes_propostas_app'] ?? 0),
                'total_previsto_m2' => round($totPrev, 2),
                'total_medido_m2' => round($totMed, 2),
                'saldo_m2' => round($totMed - $totPrev, 2),
                'porc_geral' => $pctGeral,
                'alertas_acima_previsto' => $qtdAcimaPrevisto,
            ],
            'obras' => $obras,
            'chart_obras' => $chartObras,
            'medicoes_recentes' => $recentes,
        ];
    }

    // =========================================================================
    // 2. OBRAS / PEDIDOS EM ANDAMENTO (PARA MEDIÇÃO OFICIAL)
    // =========================================================================
    public function listarObrasPedidos(string $busca = '', int $limit = 150): array
    {
        $q = trim($busca);
        $qLike = '%' . $q . '%';
        $stmt = $this->pdo->prepare("
            SELECT
                p.codigo,
                COALESCE(p.propn, '') AS propn,
                p.pedidon,
                COALESCE(p.razaosocial, '') AS cliente,
                COALESCE(p.obra, '') AS obra,
                COALESCE(p.vendedor, '') AS vendedor,
                p.data,
                COALESCE((SELECT SUM(COALESCE(pi.metros, 0)) FROM com_pedido_itens pi WHERE pi.codproposta = p.codigo), 0) AS previsto_m2,
                COALESCE((
                    SELECT SUM(COALESCE(r.quantm2, 0))
                    FROM obra_medicoes m
                    INNER JOIN obra_medicao_resumos r ON r.codmed = m.codigo
                    WHERE m.codproposta = p.codigo AND COALESCE(m.origem_arquivo, 0) = 0
                ), 0) AS medido_m2,
                COALESCE((SELECT MAX(COALESCE(m.mednumero, 0)) FROM obra_medicoes m WHERE m.codproposta = p.codigo), 0) AS ultima_med_num,
                (SELECT fp.codfechaobra FROM obra_fechamento_propostas fp WHERE fp.codprop = p.codigo LIMIT 1) AS cod_fechamento,
                (
                    SELECT UPPER(COALESCE(NULLIF(TRIM(f.posicao), ''), 'ANDAMENTO'))
                    FROM obra_fechamento_propostas fp
                    INNER JOIN obra_fechamentos f ON f.codigo = fp.codfechaobra
                    WHERE fp.codprop = p.codigo
                    LIMIT 1
                ) AS posicao_obra
            FROM com_pedidos p
            WHERE COALESCE(p.origem_arquivo, 0) = 0
              AND COALESCE(p.consfinal, 0) = 0
              AND (:q = '' OR p.propn LIKE :ql1 OR p.obra LIKE :ql2 OR p.razaosocial LIKE :ql3 OR CAST(p.codigo AS CHAR) = :q2 OR CAST(COALESCE(p.pedidon, 0) AS CHAR) = :q3)
            ORDER BY p.codigo DESC
            LIMIT :lim
        ");
        $stmt->bindValue(':q', $q);
        $stmt->bindValue(':ql1', $qLike);
        $stmt->bindValue(':ql2', $qLike);
        $stmt->bindValue(':ql3', $qLike);
        $stmt->bindValue(':q2', $q);
        $stmt->bindValue(':q3', $q);
        $stmt->bindValue(':lim', max(1, min(300, $limit)), PDO::PARAM_INT);
        $stmt->execute();

        $rows = $stmt->fetchAll();
        foreach ($rows as &$r) {
            $prev = (float)$r['previsto_m2'];
            $med = (float)$r['medido_m2'];
            $r['codigo'] = (int)$r['codigo'];
            $r['previsto_m2'] = round($prev, 2);
            $r['medido_m2'] = round($med, 2);
            $r['porc_medido'] = $prev > 0 ? round(($med * 100.0) / $prev, 1) : 0.0;
            $r['proximo_med_num'] = ((int)$r['ultima_med_num']) + 1;
        }
        return $rows;
    }

    public function obterMateriaisELocaisObra(int $codProposta): array
    {
        $stmtCab = $this->pdo->prepare("
            SELECT p.codigo, COALESCE(p.propn, '') AS propn, p.pedidon,
                   COALESCE(p.razaosocial, '') AS cliente, COALESCE(p.obra, '') AS obra,
                   COALESCE(p.vendedor, '') AS vendedor,
                   COALESCE((SELECT MAX(COALESCE(m.mednumero, 0)) FROM obra_medicoes m WHERE m.codproposta = p.codigo), 0) AS ultima_med_num
            FROM com_pedidos p
            WHERE p.codigo = :cod
            LIMIT 1
        ");
        $stmtCab->execute([':cod' => $codProposta]);
        $cab = $stmtCab->fetch();
        if (!$cab) {
            throw new RuntimeException("Obra/Pedido #{$codProposta} não encontrado.");
        }

        $stmtMat = $this->pdo->prepare("
            SELECT pi.codigomat, pi.codprod,
                   COALESCE(NULLIF(pi.material, ''), pr.material, '') AS material,
                   COALESCE(pi.cor, '') AS cor,
                   COALESCE(pi.metros, 0) AS metros,
                   COALESCE(NULLIF(pi.unid, ''), 'm²') AS unid,
                   COALESCE(NULLIF(TRIM(pr.faixa), ''), 'N') AS faixa,
                   COALESCE(pi.preco, pr.preco, 0) AS preco
            FROM com_pedido_itens pi
            LEFT JOIN cad_produtos pr ON pr.codigomat = pi.codprod
            WHERE pi.codproposta = :cod
            ORDER BY pi.codigomat
        ");
        $stmtMat->execute([':cod' => $codProposta]);
        $materiais = $stmtMat->fetchAll();

        $stmtLoc = $this->pdo->prepare("
            SELECT DISTINCT TRIM(local) AS local
            FROM obra_medicao_detalhes
            WHERE codprop = :cod AND local IS NOT NULL AND TRIM(local) <> ''
            ORDER BY local
            LIMIT 50
        ");
        $stmtLoc->execute([':cod' => $codProposta]);
        $locais = array_column($stmtLoc->fetchAll(), 'local');

        return [
            'obra' => $cab,
            'proximo_med_num' => ((int)$cab['ultima_med_num']) + 1,
            'materiais' => $materiais,
            'locais_sugeridos' => $locais,
        ];
    }

    // =========================================================================
    // 3. MEDIÇÕES OFICIAIS DE OBRAS (obra_medicoes / detalhes / resumos)
    // =========================================================================
    public function listarMedicoesObra(?int $codProposta = null, string $busca = '', int $limit = 100): array
    {
        $q = trim($busca);
        $qLike = '%' . $q . '%';
        $stmt = $this->pdo->prepare("
            SELECT m.codigo, m.data, COALESCE(m.fatparfinal, 'P') AS fatparfinal,
                   COALESCE(m.codproposta, 0) AS codproposta, m.mednumero,
                   COALESCE(m.quantm2total, 0) AS quantm2total,
                   COALESCE(m.acumtotal, 0) AS acumtotal,
                   COALESCE(m.prevtotal, 0) AS prevtotal,
                   COALESCE(m.saldototal, 0) AS saldototal,
                   COALESCE(m.obs, '') AS obs,
                   COALESCE(NULLIF(TRIM(m.faturada), ''), 'NÃO FATURADA') AS faturada,
                   COALESCE(p.propn, '') AS propn,
                   COALESCE(p.razaosocial, '') AS cliente,
                   COALESCE(p.obra, '') AS obra,
                   COALESCE(p.vendedor, '') AS vendedor
            FROM obra_medicoes m
            LEFT JOIN com_pedidos p ON p.codigo = m.codproposta
            WHERE COALESCE(m.origem_arquivo, 0) = 0
              AND (:cp IS NULL OR m.codproposta = :cp2)
              AND (:q = '' OR p.propn LIKE :ql1 OR p.obra LIKE :ql2 OR p.razaosocial LIKE :ql3 OR CAST(COALESCE(m.mednumero, 0) AS CHAR) = :q2)
            ORDER BY m.data DESC, m.codigo DESC
            LIMIT :lim
        ");
        if ($codProposta !== null && $codProposta > 0) {
            $stmt->bindValue(':cp', $codProposta, PDO::PARAM_INT);
            $stmt->bindValue(':cp2', $codProposta, PDO::PARAM_INT);
        } else {
            $stmt->bindValue(':cp', null, PDO::PARAM_NULL);
            $stmt->bindValue(':cp2', null, PDO::PARAM_NULL);
        }
        $stmt->bindValue(':q', $q);
        $stmt->bindValue(':ql1', $qLike);
        $stmt->bindValue(':ql2', $qLike);
        $stmt->bindValue(':ql3', $qLike);
        $stmt->bindValue(':q2', $q);
        $stmt->bindValue(':lim', max(1, min(300, $limit)), PDO::PARAM_INT);
        $stmt->execute();
        return $stmt->fetchAll();
    }

    public function obterMedicaoObra(int $codigo): array
    {
        $stmt = $this->pdo->prepare("
            SELECT m.codigo, m.data, COALESCE(m.fatparfinal, 'P') AS fatparfinal,
                   COALESCE(m.codproposta, 0) AS codproposta, m.mednumero,
                   COALESCE(m.quantm2total, 0) AS quantm2total,
                   COALESCE(m.acumtotal, 0) AS acumtotal,
                   COALESCE(m.prevtotal, 0) AS prevtotal,
                   COALESCE(m.saldototal, 0) AS saldototal,
                   COALESCE(m.obs, '') AS obs,
                   COALESCE(NULLIF(TRIM(m.faturada), ''), 'NÃO FATURADA') AS faturada,
                   COALESCE(p.propn, '') AS propn,
                   COALESCE(p.razaosocial, '') AS cliente,
                   COALESCE(p.obra, '') AS obra,
                   COALESCE(p.vendedor, '') AS vendedor
            FROM obra_medicoes m
            LEFT JOIN com_pedidos p ON p.codigo = m.codproposta
            WHERE m.codigo = :id
            LIMIT 1
        ");
        $stmt->execute([':id' => $codigo]);
        $cab = $stmt->fetch();
        if (!$cab) {
            throw new RuntimeException("Medição #{$codigo} não encontrada.");
        }

        $stmtDet = $this->pdo->prepare("
            SELECT d.codigo, d.codmed, d.codproduto,
                   COALESCE(d.comp, 0) AS comp, COALESCE(d.altura, 0) AS altura,
                   COALESCE(d.x, 1) AS x, COALESCE(d.totalm2, 0) AS totalm2,
                   COALESCE(d.obs, '') AS obs, COALESCE(d.local, '') AS local,
                   COALESCE(pr.material, '') AS nomeproduto,
                   COALESCE(NULLIF(TRIM(pr.faixa), ''), 'N') AS faixa
            FROM obra_medicao_detalhes d
            LEFT JOIN cad_produtos pr ON pr.codigomat = d.codproduto
            WHERE d.codmed = :id
            ORDER BY d.codigo
        ");
        $stmtDet->execute([':id' => $codigo]);
        $detalhes = $stmtDet->fetchAll();

        $stmtRes = $this->pdo->prepare("
            SELECT r.codigo, r.codmed, r.codprod,
                   COALESCE(r.quantm2, 0) AS quantm2, COALESCE(NULLIF(r.uni, ''), 'm²') AS uni,
                   COALESCE(r.descricao, '') AS descricao,
                   COALESCE(r.acumulado, 0) AS acumulado,
                   COALESCE(r.previsao, 0) AS previsao,
                   COALESCE(r.saldo, 0) AS saldo
            FROM obra_medicao_resumos r
            WHERE r.codmed = :id
            ORDER BY r.codigo
        ");
        $stmtRes->execute([':id' => $codigo]);
        $resumos = $stmtRes->fetchAll();

        $codProp = (int)$cab['codproposta'];
        $extra = $codProp > 0 ? $this->obterMateriaisELocaisObra($codProp) : ['materiais' => [], 'locais_sugeridos' => []];

        return [
            'medicao' => $cab,
            'detalhes' => $detalhes,
            'resumos' => $resumos,
            'materiais' => $extra['materiais'],
            'locais_sugeridos' => $extra['locais_sugeridos'],
        ];
    }

    public function salvarMedicaoObra(array $payload, string $usuario): array
    {
        $codigo = (int)($payload['codigo'] ?? 0);
        $codProposta = (int)($payload['codproposta'] ?? 0);
        if ($codProposta <= 0) {
            throw new InvalidArgumentException('Selecione uma Proposta / Obra válida.');
        }

        $data = trim((string)($payload['data'] ?? date('Y-m-d')));
        if (!preg_match('/^\d{4}-\d{2}-\d{2}$/', $data)) {
            $data = date('Y-m-d');
        }

        $tipo = strtoupper(trim((string)($payload['fatparfinal'] ?? 'P')));
        if (!in_array($tipo, ['P', 'F', 'A', 'O'], true)) {
            $tipo = 'P';
        }

        $medNumero = isset($payload['mednumero']) && $payload['mednumero'] !== '' ? (int)$payload['mednumero'] : null;
        $obs = trim((string)($payload['obs'] ?? ''));
        $rawDetalhes = is_array($payload['detalhes'] ?? null) ? $payload['detalhes'] : [];

        // Proteção contra edição de medição já faturada
        $faturada = $tipo === 'A' ? 'A EXECUTAR' : 'NÃO FATURADA';
        if ($codigo > 0) {
            $st = $this->pdo->prepare("SELECT COALESCE(faturada, '') FROM obra_medicoes WHERE codigo = :id");
            $st->execute([':id' => $codigo]);
            $atualFat = strtoupper(trim((string)$st->fetchColumn()));
            if ($atualFat === 'FATURADA') {
                throw new RuntimeException('Esta medição já está FATURADA e não pode ser alterada.');
            }
        }

        if ($medNumero === null || $medNumero <= 0) {
            $stMax = $this->pdo->prepare("SELECT COALESCE(MAX(mednumero), 0) + 1 FROM obra_medicoes WHERE codproposta = :cp");
            $stMax->execute([':cp' => $codProposta]);
            $medNumero = (int)$stMax->fetchColumn();
        }

        // Busca faixa e nome oficiais em cad_produtos
        $prodMap = [];
        $prodIds = array_values(array_unique(array_filter(array_map(static fn($d) => (int)($d['codproduto'] ?? 0), $rawDetalhes))));
        if (!empty($prodIds)) {
            $in = implode(',', array_fill(0, count($prodIds), '?'));
            $stP = $this->pdo->prepare("SELECT codigomat, material, COALESCE(NULLIF(TRIM(faixa),''),'N') AS faixa FROM cad_produtos WHERE codigomat IN ({$in})");
            $stP->execute($prodIds);
            foreach ($stP->fetchAll() as $p) {
                $prodMap[(int)$p['codigomat']] = $p;
            }
        }

        // Recalcula todos os detalhes com a fórmula exata do FrmMedicoes
        $detalhes = [];
        $quantM2Total = 0.0;
        foreach ($rawDetalhes as $d) {
            $codProd = isset($d['codproduto']) && (int)$d['codproduto'] > 0 ? (int)$d['codproduto'] : null;
            $faixa = $codProd !== null && isset($prodMap[$codProd])
                ? (string)$prodMap[$codProd]['faixa']
                : strtoupper(trim((string)($d['faixa'] ?? 'N')));
            $nomeProd = trim((string)($d['nomeproduto'] ?? ''));
            if ($nomeProd === '' && $codProd !== null && isset($prodMap[$codProd])) {
                $nomeProd = (string)$prodMap[$codProd]['material'];
            }
            $comp = (float)($d['comp'] ?? 0);
            $altura = (float)($d['altura'] ?? 0);
            $x = (float)($d['x'] ?? 1);
            if ($x == 0.0) {
                $x = 1.0;
            }
            $tot = self::calcularTotalM2($comp, $altura, $x, $faixa);
            $quantM2Total += $tot;

            $detalhes[] = [
                'codproduto' => $codProd,
                'nomeproduto' => $nomeProd,
                'faixa' => $faixa,
                'comp' => round($comp, 4),
                'altura' => round($altura, 4),
                'x' => round($x, 4),
                'totalm2' => $tot,
                'local' => trim((string)($d['local'] ?? '')),
                'obs' => trim((string)($d['obs'] ?? '')),
            ];
        }
        $quantM2Total = round($quantM2Total, 4);

        // Previsões por produto (com_pedido_itens)
        $previsoes = [];
        $stPrev = $this->pdo->prepare("
            SELECT codprod, SUM(COALESCE(metros, 0)) AS total
            FROM com_pedido_itens
            WHERE codproposta = :cp AND codprod IS NOT NULL
            GROUP BY codprod
        ");
        $stPrev->execute([':cp' => $codProposta]);
        foreach ($stPrev->fetchAll() as $r) {
            $previsoes[(int)$r['codprod']] = (float)$r['total'];
        }

        // Acumulado anterior por produto (medições anteriores da mesma proposta)
        $acumAnt = [];
        $stAnt = $this->pdo->prepare("
            SELECT r.codprod, SUM(COALESCE(r.quantm2, 0)) AS total
            FROM obra_medicao_resumos r
            INNER JOIN obra_medicoes m ON m.codigo = r.codmed
            WHERE m.codproposta = :cp
              AND m.codigo <> :cm
              AND COALESCE(m.mednumero, 0) < :mn
              AND r.codprod IS NOT NULL
            GROUP BY r.codprod
        ");
        $stAnt->execute([':cp' => $codProposta, ':cm' => $codigo, ':mn' => $medNumero]);
        foreach ($stAnt->fetchAll() as $r) {
            $acumAnt[(int)$r['codprod']] = (float)$r['total'];
        }

        // Gera resumo automático por produto (mesma lógica do BtnGerarResumo_Click)
        $grupos = [];
        foreach ($detalhes as $d) {
            $k = (int)($d['codproduto'] ?? 0);
            if (!isset($grupos[$k])) {
                $grupos[$k] = [
                    'codprod' => $k > 0 ? $k : null,
                    'descricao' => $d['nomeproduto'],
                    'uni' => strtoupper($d['faixa']) === 'S' ? 'M' : 'm²',
                    'quantm2' => 0.0,
                ];
            }
            $grupos[$k]['quantm2'] += $d['totalm2'];
        }

        $resumos = [];
        $acumTotal = 0.0;
        $prevTotal = 0.0;
        foreach ($grupos as $k => $g) {
            $qm2 = round($g['quantm2'], 4);
            $prev = $k > 0 && isset($previsoes[$k]) ? round($previsoes[$k], 4) : 0.0;
            $ant = $k > 0 && isset($acumAnt[$k]) ? $acumAnt[$k] : 0.0;
            $acum = round($ant + $qm2, 4);
            $saldo = round($acum - $prev, 4);

            $acumTotal += $acum;
            $prevTotal += $prev;

            $resumos[] = [
                'codprod' => $g['codprod'],
                'quantm2' => $qm2,
                'uni' => $g['uni'],
                'descricao' => $g['descricao'],
                'acumulado' => $acum,
                'previsao' => $prev,
                'saldo' => $saldo,
            ];
        }
        $saldoTotal = round($acumTotal - $prevTotal, 4);

        $this->pdo->beginTransaction();
        try {
            if ($codigo <= 0) {
                $ins = $this->pdo->prepare("
                    INSERT INTO obra_medicoes
                      (data, fatparfinal, codproposta, mednumero, quantm2total, acumtotal, prevtotal, saldototal, obs, faturada, origem_arquivo)
                    VALUES
                      (:data, :tipo, :cp, :mn, :qm2, :acum, :prev, :saldo, :obs, :fat, 0)
                ");
                $ins->execute([
                    ':data' => $data, ':tipo' => $tipo, ':cp' => $codProposta, ':mn' => $medNumero,
                    ':qm2' => $quantM2Total, ':acum' => $acumTotal, ':prev' => $prevTotal, ':saldo' => $saldoTotal,
                    ':obs' => $obs, ':fat' => $faturada,
                ]);
                $codigo = (int)$this->pdo->lastInsertId();
            } else {
                $upd = $this->pdo->prepare("
                    UPDATE obra_medicoes SET
                      data=:data, fatparfinal=:tipo, codproposta=:cp, mednumero=:mn,
                      quantm2total=:qm2, acumtotal=:acum, prevtotal=:prev, saldototal=:saldo,
                      obs=:obs, faturada=:fat
                    WHERE codigo=:id
                ");
                $upd->execute([
                    ':data' => $data, ':tipo' => $tipo, ':cp' => $codProposta, ':mn' => $medNumero,
                    ':qm2' => $quantM2Total, ':acum' => $acumTotal, ':prev' => $prevTotal, ':saldo' => $saldoTotal,
                    ':obs' => $obs, ':fat' => $faturada, ':id' => $codigo,
                ]);
            }

            $this->pdo->prepare("DELETE FROM obra_medicao_detalhes WHERE codmed = :id")->execute([':id' => $codigo]);
            $insDet = $this->pdo->prepare("
                INSERT INTO obra_medicao_detalhes
                  (codmed, codproduto, comp, altura, x, totalm2, obs, local, codprop, origem_arquivo)
                VALUES
                  (:cm, :cp, :comp, :alt, :x, :tot, :obs, :loc, :cprop, 0)
            ");
            foreach ($detalhes as $d) {
                $insDet->execute([
                    ':cm' => $codigo, ':cp' => $d['codproduto'], ':comp' => $d['comp'], ':alt' => $d['altura'],
                    ':x' => $d['x'], ':tot' => $d['totalm2'], ':obs' => $d['obs'], ':loc' => $d['local'], ':cprop' => $codProposta,
                ]);
            }

            $this->pdo->prepare("DELETE FROM obra_medicao_resumos WHERE codmed = :id")->execute([':id' => $codigo]);
            $insRes = $this->pdo->prepare("
                INSERT INTO obra_medicao_resumos
                  (codmed, codprod, quantm2, uni, descricao, acumulado, previsao, saldo, origem_arquivo)
                VALUES
                  (:cm, :cp, :qm2, :uni, :desc, :acum, :prev, :saldo, 0)
            ");
            foreach ($resumos as $r) {
                $insRes->execute([
                    ':cm' => $codigo, ':cp' => $r['codprod'], ':qm2' => $r['quantm2'], ':uni' => $r['uni'],
                    ':desc' => $r['descricao'], ':acum' => $r['acumulado'], ':prev' => $r['previsao'], ':saldo' => $r['saldo'],
                ]);
            }

            // Atualiza automaticamente a evolução da obra em obra_fechamentos (regra do Fechamento de Obra!)
            $this->sincronizarFechamentoObra($codProposta);

            $this->pdo->commit();
        } catch (Throwable $e) {
            if ($this->pdo->inTransaction()) {
                $this->pdo->rollBack();
            }
            throw $e;
        }

        $this->registrarLog($usuario, 'App Medições', 'APP_MEDICAO_SALVA', "Medição Nº {$medNumero} (Cód {$codigo}) | Obra/Pedido #{$codProposta} | Total {$quantM2Total} m²");

        return $this->obterMedicaoObra($codigo);
    }

    public function excluirMedicaoObra(int $codigo, string $usuario): void
    {
        $st = $this->pdo->prepare("SELECT codproposta, mednumero, COALESCE(faturada, '') AS faturada FROM obra_medicoes WHERE codigo = :id");
        $st->execute([':id' => $codigo]);
        $row = $st->fetch();
        if (!$row) {
            throw new RuntimeException("Medição #{$codigo} não encontrada.");
        }
        if (strtoupper(trim((string)$row['faturada'])) === 'FATURADA') {
            throw new RuntimeException('Esta medição já está FATURADA e não pode ser excluída.');
        }

        $codProposta = (int)$row['codproposta'];
        $this->pdo->beginTransaction();
        try {
            $this->pdo->prepare("DELETE FROM obra_medicao_detalhes WHERE codmed = :id")->execute([':id' => $codigo]);
            $this->pdo->prepare("DELETE FROM obra_medicao_resumos WHERE codmed = :id")->execute([':id' => $codigo]);
            $this->pdo->prepare("DELETE FROM obra_medicoes WHERE codigo = :id")->execute([':id' => $codigo]);
            if ($codProposta > 0) {
                $this->sincronizarFechamentoObra($codProposta);
            }
            $this->pdo->commit();
        } catch (Throwable $e) {
            if ($this->pdo->inTransaction()) {
                $this->pdo->rollBack();
            }
            throw $e;
        }

        $this->registrarLog($usuario, 'App Medições', 'APP_MEDICAO_EXCLUIDA', "Medição Nº {$row['mednumero']} (Cód {$codigo}) excluída via App Android");
    }

    /**
     * Atualiza metragemfinal, previsao, porcmedido e kgrm2 em `obra_fechamentos`
     * seguindo a mesma regra do FechamentoObraRepository.AplicarConsolidacao.
     */
    private function sincronizarFechamentoObra(int $codProposta): void
    {
        $stF = $this->pdo->prepare("SELECT DISTINCT codfechaobra FROM obra_fechamento_propostas WHERE codprop = :cp");
        $stF->execute([':cp' => $codProposta]);
        $fechIds = array_column($stF->fetchAll(), 'codfechaobra');

        foreach ($fechIds as $codFecha) {
            $codFecha = (int)$codFecha;
            $stSum = $this->pdo->prepare("
                SELECT
                    COALESCE((
                        SELECT SUM(COALESCE(pi.metros, 0))
                        FROM obra_fechamento_propostas fp
                        INNER JOIN com_pedido_itens pi ON pi.codproposta = fp.codprop
                        WHERE fp.codfechaobra = :f1
                    ), 0) AS prev_m2,
                    COALESCE((
                        SELECT SUM(COALESCE(r.quantm2, 0))
                        FROM obra_fechamento_propostas fp
                        INNER JOIN obra_medicoes m ON m.codproposta = fp.codprop AND COALESCE(m.origem_arquivo, 0) = 0
                        INNER JOIN obra_medicao_resumos r ON r.codmed = m.codigo
                        WHERE fp.codfechaobra = :f2
                    ), 0) AS med_m2,
                    COALESCE(consumomat, 0) AS consumo_mat
                FROM obra_fechamentos
                WHERE codigo = :f3
            ");
            $stSum->execute([':f1' => $codFecha, ':f2' => $codFecha, ':f3' => $codFecha]);
            $s = $stSum->fetch();
            if (!$s) {
                continue;
            }
            $prev = round((float)$s['prev_m2'], 4);
            $med = round((float)$s['med_m2'], 4);
            $cons = (float)$s['consumo_mat'];
            $porc = $prev > 0 ? round(($med * 100.0) / $prev, 2) : 0.0;
            $kgrm2 = $med > 0 ? round($cons / $med, 2) : 0.0;

            $upd = $this->pdo->prepare("
                UPDATE obra_fechamentos
                SET metragemfinal = :med,
                    previsao = CASE WHEN :prev > 0 THEN :prev2 ELSE previsao END,
                    porcmedido = :porc,
                    kgrm2 = CASE WHEN :med2 > 0 THEN :kg ELSE kgrm2 END
                WHERE codigo = :id
            ");
            $upd->execute([
                ':med' => $med, ':prev' => $prev, ':prev2' => $prev,
                ':porc' => $porc, ':med2' => $med, ':kg' => $kgrm2, ':id' => $codFecha,
            ]);
        }
    }

    // =========================================================================
    // 4. PROPOSTAS — MEDIÇÃO DE ORÇAMENTO EM CAMPO (PRÉ-OBRA)
    // =========================================================================
    public function listarPropostas(string $busca = '', string $status = 'TODAS', int $limit = 120): array
    {
        $this->garantirTabelasPropostaMedicao();

        $q = trim($busca);
        $qLike = '%' . $q . '%';
        $st = strtoupper(trim($status));

        $stmt = $this->pdo->prepare("
            SELECT
                p.codigo,
                COALESCE(p.propn, '') AS propn,
                p.data,
                COALESCE(p.razaosocial, '') AS cliente,
                COALESCE(p.obra, '') AS obra,
                COALESCE(p.vendedor, '') AS vendedor,
                COALESCE(NULLIF(TRIM(p.fechado), ''), 'NA') AS fechado,
                COALESCE(p.valorbruto, 0) AS valorbruto,
                COALESCE((SELECT SUM(COALESCE(i.metros, 0)) FROM com_proposta_itens i WHERE i.codproposta = p.codigo), 0) AS total_m2_proposta,
                COALESCE((SELECT COUNT(*) FROM com_proposta_itens i WHERE i.codproposta = p.codigo), 0) AS qtd_itens,
                (
                    SELECT ped.codigo
                    FROM com_pedidos ped
                    WHERE ped.propn = p.propn AND COALESCE(ped.origem_arquivo, 0) = 0 AND COALESCE(ped.consfinal, 0) = 0
                    ORDER BY ped.codigo DESC
                    LIMIT 1
                ) AS cod_pedido_obra,
                (SELECT MAX(am.codigo) FROM app_proposta_medicoes am WHERE am.codproposta = p.codigo) AS cod_medicao_app,
                COALESCE((SELECT am.quantm2total FROM app_proposta_medicoes am WHERE am.codproposta = p.codigo ORDER BY am.codigo DESC LIMIT 1), 0) AS medido_app_m2,
                COALESCE((SELECT am.aplicada_proposta FROM app_proposta_medicoes am WHERE am.codproposta = p.codigo ORDER BY am.codigo DESC LIMIT 1), 0) AS aplicada_proposta
            FROM com_propostas p
            WHERE COALESCE(p.origem_arquivo, 0) = 0
              AND (
                  :st = 'TODAS'
                  OR (:st2 = 'ABERTAS' AND UPPER(COALESCE(NULLIF(TRIM(p.fechado), ''), 'NA')) = 'NA')
                  OR (:st3 = 'APROVADAS' AND UPPER(COALESCE(NULLIF(TRIM(p.fechado), ''), 'NA')) <> 'NA')
              )
              AND (:q = '' OR p.propn LIKE :ql1 OR p.obra LIKE :ql2 OR p.razaosocial LIKE :ql3 OR CAST(p.codigo AS CHAR) = :q2)
            ORDER BY p.codigo DESC
            LIMIT :lim
        ");
        $stmt->bindValue(':st', $st);
        $stmt->bindValue(':st2', $st);
        $stmt->bindValue(':st3', $st);
        $stmt->bindValue(':q', $q);
        $stmt->bindValue(':ql1', $qLike);
        $stmt->bindValue(':ql2', $qLike);
        $stmt->bindValue(':ql3', $qLike);
        $stmt->bindValue(':q2', $q);
        $stmt->bindValue(':lim', max(1, min(300, $limit)), PDO::PARAM_INT);
        $stmt->execute();

        $rows = $stmt->fetchAll();
        foreach ($rows as &$r) {
            $r['codigo'] = (int)$r['codigo'];
            $r['total_m2_proposta'] = round((float)$r['total_m2_proposta'], 2);
            $r['medido_app_m2'] = round((float)$r['medido_app_m2'], 2);
            $r['valorbruto'] = round((float)$r['valorbruto'], 2);
            $r['cod_pedido_obra'] = $r['cod_pedido_obra'] !== null ? (int)$r['cod_pedido_obra'] : null;
            $r['cod_medicao_app'] = $r['cod_medicao_app'] !== null ? (int)$r['cod_medicao_app'] : null;
            $r['aplicada_proposta'] = (int)$r['aplicada_proposta'] === 1;
        }
        return $rows;
    }

    public function obterMedicaoProposta(int $codProposta): array
    {
        $this->garantirTabelasPropostaMedicao();

        $stProp = $this->pdo->prepare("
            SELECT p.codigo, COALESCE(p.propn, '') AS propn, p.data,
                   COALESCE(p.razaosocial, '') AS cliente, COALESCE(p.obra, '') AS obra,
                   COALESCE(p.endereco, '') AS endereco, COALESCE(p.vendedor, '') AS vendedor,
                   COALESCE(NULLIF(TRIM(p.fechado), ''), 'NA') AS fechado,
                   COALESCE(p.valorbruto, 0) AS valorbruto,
                   (
                       SELECT ped.codigo
                       FROM com_pedidos ped
                       WHERE ped.propn = p.propn AND COALESCE(ped.origem_arquivo, 0) = 0 AND COALESCE(ped.consfinal, 0) = 0
                       ORDER BY ped.codigo DESC
                       LIMIT 1
                   ) AS cod_pedido_obra
            FROM com_propostas p
            WHERE p.codigo = :id
            LIMIT 1
        ");
        $stProp->execute([':id' => $codProposta]);
        $prop = $stProp->fetch();
        if (!$prop) {
            throw new RuntimeException("Proposta #{$codProposta} não encontrada.");
        }

        $stItens = $this->pdo->prepare("
            SELECT i.codigomat, i.codprod,
                   COALESCE(NULLIF(i.material, ''), pr.material, '') AS material,
                   COALESCE(i.cor, '') AS cor,
                   COALESCE(i.metros, 0) AS metros,
                   COALESCE(i.preco, pr.preco, 0) AS preco,
                   COALESCE(i.totalprod, 0) AS totalprod,
                   COALESCE(NULLIF(i.unid, ''), 'm²') AS unid,
                   COALESCE(NULLIF(TRIM(pr.faixa), ''), 'N') AS faixa
            FROM com_proposta_itens i
            LEFT JOIN cad_produtos pr ON pr.codigomat = i.codprod
            WHERE i.codproposta = :id
            ORDER BY i.codigomat
        ");
        $stItens->execute([':id' => $codProposta]);
        $materiais = $stItens->fetchAll();

        $stMed = $this->pdo->prepare("
            SELECT * FROM app_proposta_medicoes
            WHERE codproposta = :id
            ORDER BY codigo DESC
            LIMIT 1
        ");
        $stMed->execute([':id' => $codProposta]);
        $med = $stMed->fetch();

        $detalhes = [];
        if ($med) {
            $stDet = $this->pdo->prepare("
                SELECT codigo, codmed, codproduto, nomeproduto, cor, faixa, local, comp, altura, x, totalm2, COALESCE(obs, '') AS obs
                FROM app_proposta_medicao_itens
                WHERE codmed = :cm
                ORDER BY codigo
            ");
            $stDet->execute([':cm' => (int)$med['codigo']]);
            $detalhes = $stDet->fetchAll();
        }

        return [
            'proposta' => $prop,
            'materiais' => $materiais,
            'medicao' => $med ?: null,
            'detalhes' => $detalhes,
        ];
    }

    public function salvarMedicaoProposta(array $payload, string $usuario): array
    {
        $this->garantirTabelasPropostaMedicao();

        $codProposta = (int)($payload['codproposta'] ?? 0);
        if ($codProposta <= 0) {
            throw new InvalidArgumentException('Proposta inválida.');
        }

        $stProp = $this->pdo->prepare("SELECT codigo, COALESCE(propn, '') AS propn FROM com_propostas WHERE codigo = :id LIMIT 1");
        $stProp->execute([':id' => $codProposta]);
        $prop = $stProp->fetch();
        if (!$prop) {
            throw new RuntimeException("Proposta #{$codProposta} não encontrada.");
        }

        $codMed = (int)($payload['codmed'] ?? 0);
        $data = trim((string)($payload['data'] ?? date('Y-m-d')));
        if (!preg_match('/^\d{4}-\d{2}-\d{2}$/', $data)) {
            $data = date('Y-m-d');
        }
        $obs = trim((string)($payload['obs'] ?? ''));
        $aplicar = !empty($payload['aplicar_na_proposta']);
        $rawDetalhes = is_array($payload['detalhes'] ?? null) ? $payload['detalhes'] : [];

        $detalhes = [];
        $totalM2 = 0.0;
        $porProduto = [];
        foreach ($rawDetalhes as $d) {
            $codProd = isset($d['codproduto']) && (int)$d['codproduto'] > 0 ? (int)$d['codproduto'] : null;
            $faixa = strtoupper(trim((string)($d['faixa'] ?? 'N'))) === 'S' ? 'S' : 'N';
            $comp = (float)($d['comp'] ?? 0);
            $altura = (float)($d['altura'] ?? 0);
            $x = (float)($d['x'] ?? 1);
            if ($x == 0.0) {
                $x = 1.0;
            }
            $tot = self::calcularTotalM2($comp, $altura, $x, $faixa);
            $totalM2 += $tot;

            $nome = trim((string)($d['nomeproduto'] ?? ''));
            $cor = trim((string)($d['cor'] ?? ''));
            $detalhes[] = [
                'codproduto' => $codProd,
                'nomeproduto' => $nome,
                'cor' => $cor,
                'faixa' => $faixa,
                'local' => trim((string)($d['local'] ?? '')),
                'comp' => round($comp, 4),
                'altura' => round($altura, 4),
                'x' => round($x, 4),
                'totalm2' => $tot,
                'obs' => trim((string)($d['obs'] ?? '')),
            ];

            $key = ($codProd ?? 0) . '|' . strtoupper($nome);
            if (!isset($porProduto[$key])) {
                $porProduto[$key] = ['codproduto' => $codProd, 'nome' => $nome, 'cor' => $cor, 'faixa' => $faixa, 'm2' => 0.0];
            }
            $porProduto[$key]['m2'] += $tot;
        }
        $totalM2 = round($totalM2, 4);

        $this->pdo->beginTransaction();
        try {
            if ($codMed <= 0) {
                $stEx = $this->pdo->prepare("SELECT codigo FROM app_proposta_medicoes WHERE codproposta = :cp ORDER BY codigo DESC LIMIT 1");
                $stEx->execute([':cp' => $codProposta]);
                $codMed = (int)($stEx->fetchColumn() ?: 0);
            }

            if ($codMed <= 0) {
                $ins = $this->pdo->prepare("
                    INSERT INTO app_proposta_medicoes (codproposta, propn, data, mednumero, tipo, quantm2total, obs, aplicada_proposta, aplicada_em, usuario)
                    VALUES (:cp, :pn, :dt, 1, 'O', :tot, :obs, :apl, :aplem, :usr)
                ");
                $ins->execute([
                    ':cp' => $codProposta, ':pn' => $prop['propn'], ':dt' => $data, ':tot' => $totalM2,
                    ':obs' => $obs, ':apl' => $aplicar ? 1 : 0, ':aplem' => $aplicar ? date('Y-m-d H:i:s') : null, ':usr' => $usuario,
                ]);
                $codMed = (int)$this->pdo->lastInsertId();
            } else {
                $upd = $this->pdo->prepare("
                    UPDATE app_proposta_medicoes
                    SET data = :dt, quantm2total = :tot, obs = :obs, usuario = :usr,
                        aplicada_proposta = CASE WHEN :apl = 1 THEN 1 ELSE aplicada_proposta END,
                        aplicada_em = CASE WHEN :apl2 = 1 THEN NOW() ELSE aplicada_em END
                    WHERE codigo = :id
                ");
                $upd->execute([
                    ':dt' => $data, ':tot' => $totalM2, ':obs' => $obs, ':usr' => $usuario,
                    ':apl' => $aplicar ? 1 : 0, ':apl2' => $aplicar ? 1 : 0, ':id' => $codMed,
                ]);
            }

            $this->pdo->prepare("DELETE FROM app_proposta_medicao_itens WHERE codmed = :cm")->execute([':cm' => $codMed]);
            $insIt = $this->pdo->prepare("
                INSERT INTO app_proposta_medicao_itens
                  (codmed, codproposta, codproduto, nomeproduto, cor, faixa, local, comp, altura, x, totalm2, obs)
                VALUES
                  (:cm, :cp, :cprod, :nome, :cor, :fx, :loc, :comp, :alt, :x, :tot, :obs)
            ");
            foreach ($detalhes as $d) {
                $insIt->execute([
                    ':cm' => $codMed, ':cp' => $codProposta, ':cprod' => $d['codproduto'], ':nome' => $d['nomeproduto'],
                    ':cor' => $d['cor'], ':fx' => $d['faixa'], ':loc' => $d['local'], ':comp' => $d['comp'],
                    ':alt' => $d['altura'], ':x' => $d['x'], ':tot' => $d['totalm2'], ':obs' => $d['obs'],
                ]);
            }

            // Aplica as metragens medidas diretamente nos itens da Proposta + recalcula ValorBruto
            if ($aplicar && !empty($porProduto)) {
                foreach ($porProduto as $grp) {
                    $m2 = round($grp['m2'], 2);
                    $codProd = $grp['codproduto'];
                    $rowItem = null;
                    if ($codProd !== null && $codProd > 0) {
                        $stFind = $this->pdo->prepare("SELECT codigomat, COALESCE(preco, 0) AS preco, COALESCE(kgrm2, 0) AS kgrm2 FROM com_proposta_itens WHERE codproposta = :cp AND codprod = :prod LIMIT 1");
                        $stFind->execute([':cp' => $codProposta, ':prod' => $codProd]);
                        $rowItem = $stFind->fetch();
                    }
                    if ($rowItem) {
                        $preco = (float)$rowItem['preco'];
                        $kgrm2 = (float)$rowItem['kgrm2'];
                        $totalProd = round($m2 * $preco, 2);
                        $totKilos = round($m2 * $kgrm2, 2);
                        $this->pdo->prepare("
                            UPDATE com_proposta_itens
                            SET metros = :m2, totalprod = :tp, totalkilos = :tk
                            WHERE codigomat = :id
                        ")->execute([':m2' => $m2, ':tp' => $totalProd, ':tk' => $totKilos, ':id' => (int)$rowItem['codigomat']]);
                    } elseif ($codProd !== null && $codProd > 0) {
                        $stCad = $this->pdo->prepare("SELECT codigomat, material, COALESCE(preco,0) AS preco, COALESCE(kgrm2,0) AS kgrm2, COALESCE(cor,'') AS cor, COALESCE(cartela,'') AS cartela FROM cad_produtos WHERE codigomat = :id LIMIT 1");
                        $stCad->execute([':id' => $codProd]);
                        $cad = $stCad->fetch();
                        if ($cad) {
                            $preco = (float)$cad['preco'];
                            $kgrm2 = (float)$cad['kgrm2'];
                            $unid = $grp['faixa'] === 'S' ? 'M' : 'm²';
                            $this->pdo->prepare("
                                INSERT INTO com_proposta_itens
                                  (codproposta, codprod, material, metros, cor, cartela, preco, kgrm2, totalprod, totalkilos, unid, origem_arquivo)
                                VALUES
                                  (:cp, :prod, :mat, :m2, :cor, :cart, :preco, :kgrm2, :tp, :tk, :unid, 0)
                            ")->execute([
                                ':cp' => $codProposta, ':prod' => $codProd, ':mat' => $cad['material'],
                                ':m2' => $m2, ':cor' => $grp['cor'] !== '' ? $grp['cor'] : $cad['cor'],
                                ':cart' => $cad['cartela'], ':preco' => $preco, ':kgrm2' => $kgrm2,
                                ':tp' => round($m2 * $preco, 2), ':tk' => round($m2 * $kgrm2, 2), ':unid' => $unid,
                            ]);
                        }
                    }
                }

                // Recalcula valorbruto da proposta
                $this->pdo->prepare("
                    UPDATE com_propostas
                    SET valorbruto = COALESCE((SELECT SUM(COALESCE(totalprod, 0)) FROM com_proposta_itens WHERE codproposta = :cp1), 0)
                    WHERE codigo = :cp2
                ")->execute([':cp1' => $codProposta, ':cp2' => $codProposta]);
            }

            $this->pdo->commit();
        } catch (Throwable $e) {
            if ($this->pdo->inTransaction()) {
                $this->pdo->rollBack();
            }
            throw $e;
        }

        $acao = $aplicar ? 'APP_MEDICAO_PROPOSTA_APLICADA' : 'APP_MEDICAO_PROPOSTA_SALVA';
        $this->registrarLog($usuario, 'App Medições', $acao, "Proposta {$prop['propn']} (#{$codProposta}) | Total medido: {$totalM2} m²");

        return $this->obterMedicaoProposta($codProposta);
    }

    public function buscarProdutos(string $busca = '', int $limit = 60): array
    {
        $q = trim($busca);
        $qLike = '%' . $q . '%';
        $stmt = $this->pdo->prepare("
            SELECT p.codigomat AS codprod, COALESCE(p.material, '') AS material,
                   COALESCE(p.cor, '') AS cor, COALESCE(p.preco, 0) AS preco,
                   COALESCE(NULLIF(TRIM(p.faixa), ''), 'N') AS faixa
            FROM cad_produtos p
            WHERE UPPER(COALESCE(NULLIF(TRIM(p.ativo), ''), 'SIM')) NOT IN ('NAO', 'NÃO', 'N', '0')
              AND COALESCE(p.codformulacao, 0) > 0
              AND EXISTS (SELECT 1 FROM prod_formulacoes f WHERE f.codformulacao = p.codformulacao)
              AND COALESCE(p.preco, 0) > 0
              AND NULLIF(TRIM(COALESCE(p.cor, '')), '') IS NOT NULL
              AND UPPER(COALESCE(NULLIF(TRIM(p.faixa), ''), 'N')) = 'N'
              AND (:q = '' OR p.material LIKE :ql1 OR p.cor LIKE :ql2 OR CAST(p.codigomat AS CHAR) = :q2)
            ORDER BY p.material
            LIMIT :lim
        ");
        $stmt->bindValue(':q', $q);
        $stmt->bindValue(':ql1', $qLike);
        $stmt->bindValue(':ql2', $qLike);
        $stmt->bindValue(':q2', $q);
        $stmt->bindValue(':lim', max(1, min(150, $limit)), PDO::PARAM_INT);
        $stmt->execute();
        return $stmt->fetchAll();
    }

    private function registrarLog(string $usuario, string $modulo, string $acao, string $detalhes): void
    {
        try {
            $stmt = $this->pdo->prepare("INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (:u, :m, :a, :d)");
            $stmt->execute([':u' => $usuario, ':m' => $modulo, ':a' => $acao, ':d' => $detalhes]);
        } catch (Throwable $e) {
            // Não interrompe operação
        }
    }
}
