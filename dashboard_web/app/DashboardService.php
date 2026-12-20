<?php
/**
 * Serviço Analítico Gerencial — Tecnocril Indústria e Comércio de Tintas
 *
 * Consultas 100% parametrizadas (sem reutilização de placeholders nomeados, compatível
 * com PDO::ATTR_EMULATE_PREPARES => false e MySQL 8.0 ONLY_FULL_GROUP_BY).
 * Espelha fielmente as regras de negócio dos repositórios C# WinForms (.NET 4.8).
 */

declare(strict_types=1);

final class DashboardService
{
    private PDO $pdo;

    public function __construct(PDO $pdo)
    {
        $this->pdo = $pdo;
    }

    /**
     * Normaliza período e origem (`PRODUCAO` = origem_arquivo 0, ou `TODAS` = Produção + Arquivo Histórico).
     */
    public static function normalizeFilters(?string $dataIni, ?string $dataFim, ?string $origem): array
    {
        $hoje = new DateTimeImmutable('today');
        $defaultIni = $hoje->modify('first day of this month')->format('Y-m-d');
        $defaultFim = $hoje->modify('last day of this month')->format('Y-m-d');

        $ini = self::validDate($dataIni) ?? $defaultIni;
        $fim = self::validDate($dataFim) ?? $defaultFim;
        if ($ini > $fim) {
            [$ini, $fim] = [$fim, $ini];
        }

        $orig = strtoupper(trim((string)$origem));
        if (!in_array($orig, ['PRODUCAO', 'TODAS'], true)) {
            $orig = 'PRODUCAO';
        }

        return [
            'data_ini' => $ini,
            'data_fim' => $fim,
            'origem' => $orig,
            'incluir_arquivo' => ($orig === 'TODAS'),
        ];
    }

    private static function validDate(?string $value): ?string
    {
        if ($value === null || trim($value) === '') {
            return null;
        }
        $dt = DateTimeImmutable::createFromFormat('Y-m-d', trim($value));
        if (!$dt || $dt->format('Y-m-d') !== trim($value)) {
            return null;
        }
        return $dt->format('Y-m-d');
    }

    private static function arqClause(bool $incluirArquivo, string $alias = ''): string
    {
        if ($incluirArquivo) {
            return '';
        }
        $col = $alias !== '' ? "{$alias}.origem_arquivo" : 'origem_arquivo';
        return " AND COALESCE({$col}, 0) = 0";
    }

    // =========================================================================
    // 1. VISÃO EXECUTIVA (DIRETORIA & GERÊNCIA FINANCEIRA)
    // =========================================================================
    public function getExecutiveOverview(string $dataIni, string $dataFim, bool $incluirArquivo): array
    {
        $dtIni = new DateTimeImmutable($dataIni);
        $dtFim = new DateTimeImmutable($dataFim);
        $dias = max(1, (int)$dtIni->diff($dtFim)->days + 1);
        $prevFim = $dtIni->modify('-1 day')->format('Y-m-d');
        $prevIni = $dtIni->modify("-{$dias} days")->format('Y-m-d');

        $arq = self::arqClause($incluirArquivo);

        // 1.1 Faturamento Líquido no período (somando acres1..4 e subtraindo desc1..6 — regra Etapa 6)
        $sqlFat = "
            SELECT
                COUNT(*) AS qtd_faturas,
                ROUND(COALESCE(SUM(COALESCE(metragemtotal, 0)), 0), 2) AS metragem_total,
                ROUND(COALESCE(SUM(
                    COALESCE(totalbruto, 0)
                    + (COALESCE(acres1,0) + COALESCE(acres2,0) + COALESCE(acres3,0) + COALESCE(acres4,0))
                    - (COALESCE(desc1,0) + COALESCE(desc2,0) + COALESCE(desc3,0) + COALESCE(desc4,0) + COALESCE(desc5,0) + COALESCE(desc6,0))
                ), 0), 2) AS total_liquido
            FROM fat_faturamentos
            WHERE datafaturamento >= :ini AND datafaturamento <= :fim
            {$arq}
        ";
        $stFat = $this->pdo->prepare($sqlFat);
        $stFat->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $fatRow = $stFat->fetch() ?: [];

        $stFatAnt = $this->pdo->prepare($sqlFat);
        $stFatAnt->execute([':ini' => $prevIni, ':fim' => $prevFim]);
        $fatAntRow = $stFatAnt->fetch() ?: [];

        // 1.2 Receita Efetivamente Recebida no período (fin_contas_receber baixados por datapgto)
        $sqlRec = "
            SELECT
                COUNT(*) AS qtd_baixas,
                ROUND(COALESCE(SUM(
                    COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)
                ), 0), 2) AS receita_recebida,
                ROUND(COALESCE(SUM(COALESCE(juros, 0)), 0), 2) AS total_juros,
                ROUND(COALESCE(SUM(COALESCE(desconto, 0)), 0), 2) AS total_desconto
            FROM fin_contas_receber
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
              AND datapgto >= :ini AND datapgto <= :fim
            {$arq}
        ";
        $stRec = $this->pdo->prepare($sqlRec);
        $stRec->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $recRow = $stRec->fetch() ?: [];

        $stRecAnt = $this->pdo->prepare($sqlRec);
        $stRecAnt->execute([':ini' => $prevIni, ':fim' => $prevFim]);
        $recAntRow = $stRecAnt->fetch() ?: [];

        // 1.3 Saídas Pagas no período (Contas a Pagar + Despesas Fixas quitadas)
        $stPag = $this->pdo->prepare("
            SELECT
                COUNT(*) AS qtd_pagas,
                ROUND(COALESCE(SUM(
                    COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)
                ), 0), 2) AS total_pago
            FROM fin_contas_pagar
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
              AND datapgto >= :ini AND datapgto <= :fim
        ");
        $stPag->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $pagRow = $stPag->fetch() ?: [];

        $stFix = $this->pdo->prepare("
            SELECT
                COUNT(*) AS qtd_fixas,
                ROUND(COALESCE(SUM(COALESCE(NULLIF(valorpago, 0), COALESCE(valor, 0))), 0), 2) AS total_fixas
            FROM fin_despesas_fixas
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
              AND datapagamento >= :ini AND datapagamento <= :fim
        ");
        $stFix->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $fixRow = $stFix->fetch() ?: [];

        // 1.4 Saldo Atual do Fluxo de Caixa + Movimento no Período
        $saldoCaixaAtual = (float)($this->pdo->query("
            SELECT ROUND(COALESCE(SUM(COALESCE(entrada, 0) - COALESCE(saida, 0)), 0), 2)
            FROM fin_fluxo_caixa
        ")->fetchColumn() ?: 0);

        $stFluxoPer = $this->pdo->prepare("
            SELECT
                ROUND(COALESCE(SUM(COALESCE(entrada, 0)), 0), 2) AS entradas,
                ROUND(COALESCE(SUM(COALESCE(saida, 0)), 0), 2) AS saidas
            FROM fin_fluxo_caixa
            WHERE data >= :ini AND data <= :fim
        ");
        $stFluxoPer->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $fluxoPer = $stFluxoPer->fetch() ?: [];

        // 1.5 Inadimplência a Receber e Contas a Pagar Vencidas (posição atual)
        $stInad = $this->pdo->query("
            SELECT
                COUNT(*) AS qtd_vencidos,
                COUNT(DISTINCT NULLIF(TRIM(razaosocial), '')) AS clientes_inadimplentes,
                ROUND(COALESCE(SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))), 0), 2) AS valor_vencido
            FROM fin_contas_receber
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
              AND vencimento < CURDATE()
            {$arq}
        ");
        $inadRow = $stInad->fetch() ?: [];

        $stPagVenc = $this->pdo->query("
            SELECT
                COUNT(*) AS qtd_pag_venc,
                ROUND(COALESCE(SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))), 0), 2) AS valor_pag_venc
            FROM fin_contas_pagar
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
              AND vencimento < CURDATE()
        ");
        $pagVencRow = $stPagVenc->fetch() ?: [];

        // 1.6 Obras & Pipeline Comercial
        $obrasRow = $this->pdo->query("
            SELECT
                COUNT(*) AS total_obras,
                SUM(CASE WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO')) = 'ANDAMENTO' THEN 1 ELSE 0 END) AS obras_andamento,
                SUM(CASE WHEN UPPER(COALESCE(posicao, '')) = 'PARADA' THEN 1 ELSE 0 END) AS obras_paradas,
                SUM(CASE WHEN UPPER(COALESCE(posicao, '')) = 'FECHADA' THEN 1 ELSE 0 END) AS obras_fechadas,
                ROUND(COALESCE(SUM(CASE WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO')) = 'ANDAMENTO' THEN COALESCE(lucroobra, 0) ELSE 0 END), 0), 2) AS lucro_andamento,
                ROUND(COALESCE(SUM(COALESCE(lucroobra, 0)), 0), 2) AS lucro_total
            FROM obra_fechamentos
            WHERE 1=1 {$arq}
        ")->fetch() ?: [];

        $stProp = $this->pdo->prepare("
            SELECT
                COUNT(*) AS total_propostas,
                SUM(CASE WHEN UPPER(COALESCE(fechado, '')) IN ('AC', 'AS') THEN 1 ELSE 0 END) AS aprovadas,
                ROUND(COALESCE(SUM(COALESCE(NULLIF(valorliquido, 0), valorbruto, 0)), 0), 2) AS valor_emitido,
                ROUND(COALESCE(SUM(CASE WHEN UPPER(COALESCE(fechado, '')) IN ('AC', 'AS') THEN COALESCE(NULLIF(valorliquido, 0), valorbruto, 0) ELSE 0 END), 0), 2) AS valor_aprovado
            FROM com_propostas
            WHERE COALESCE(consfinal, 0) = 0
              AND data >= :ini AND data <= :fim
            {$arq}
        ");
        $stProp->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $propRow = $stProp->fetch() ?: [];

        // 1.7 Séries 12 meses (até o mês de dataFim)
        $serieFim = $dtFim->modify('last day of this month')->format('Y-m-d');
        $serieIni = $dtFim->modify('first day of -11 months')->format('Y-m-d');

        $serieRecPag = $this->getSerieRecebidoVsPago12m($serieIni, $serieFim, $incluirArquivo);
        $serieFluxo = $this->getSerieFluxo12m($serieIni, $serieFim);
        $serieFatProp = $this->getSerieFaturamentoVsPropostas12m($serieIni, $serieFim, $incluirArquivo);
        $topObras = $this->getTopObrasResultado($incluirArquivo, 8);

        $fatAtual = (float)($fatRow['total_liquido'] ?? 0);
        $fatAnt = (float)($fatAntRow['total_liquido'] ?? 0);
        $varFat = $fatAnt > 0 ? round((($fatAtual - $fatAnt) / $fatAnt) * 100, 1) : null;

        $recAtual = (float)($recRow['receita_recebida'] ?? 0);
        $recAnt = (float)($recAntRow['receita_recebida'] ?? 0);
        $varRec = $recAnt > 0 ? round((($recAtual - $recAnt) / $recAnt) * 100, 1) : null;

        $saidasPagas = round((float)($pagRow['total_pago'] ?? 0) + (float)($fixRow['total_fixas'] ?? 0), 2);
        $totProp = (int)($propRow['total_propostas'] ?? 0);
        $aprovProp = (int)($propRow['aprovadas'] ?? 0);
        $taxaConv = $totProp > 0 ? round(($aprovProp / $totProp) * 100, 1) : 0.0;

        $entradasPer = (float)($fluxoPer['entradas'] ?? 0);
        $saidasPer = (float)($fluxoPer['saidas'] ?? 0);

        return [
            'periodo' => ['data_ini' => $dataIni, 'data_fim' => $dataFim, 'origem' => $incluirArquivo ? 'TODAS' : 'PRODUCAO'],
            'atualizacao' => $this->getDataFreshness(),
            'kpis' => [
                'faturamento_liquido' => $fatAtual,
                'faturamento_anterior' => $fatAnt,
                'variacao_faturamento_pct' => $varFat,
                'qtd_faturas' => (int)($fatRow['qtd_faturas'] ?? 0),
                'metragem_faturada' => (float)($fatRow['metragem_total'] ?? 0),

                'receita_recebida' => $recAtual,
                'receita_anterior' => $recAnt,
                'variacao_receita_pct' => $varRec,
                'qtd_baixas_rec' => (int)($recRow['qtd_baixas'] ?? 0),
                'total_juros_rec' => (float)($recRow['total_juros'] ?? 0),

                'saidas_pagas' => $saidasPagas,
                'qtd_saidas_pagas' => (int)($pagRow['qtd_pagas'] ?? 0) + (int)($fixRow['qtd_fixas'] ?? 0),
                'saldo_operacional_periodo' => round($recAtual - $saidasPagas, 2),

                'saldo_caixa_atual' => $saldoCaixaAtual,
                'fluxo_entradas_periodo' => $entradasPer,
                'fluxo_saidas_periodo' => $saidasPer,
                'fluxo_liquido_periodo' => round($entradasPer - $saidasPer, 2),

                'inadimplencia_valor' => (float)($inadRow['valor_vencido'] ?? 0),
                'inadimplencia_qtd' => (int)($inadRow['qtd_vencidos'] ?? 0),
                'clientes_inadimplentes' => (int)($inadRow['clientes_inadimplentes'] ?? 0),
                'pagar_vencido_valor' => (float)($pagVencRow['valor_pag_venc'] ?? 0),
                'pagar_vencido_qtd' => (int)($pagVencRow['qtd_pag_venc'] ?? 0),

                'obras_andamento' => (int)($obrasRow['obras_andamento'] ?? 0),
                'obras_paradas' => (int)($obrasRow['obras_paradas'] ?? 0),
                'obras_fechadas' => (int)($obrasRow['obras_fechadas'] ?? 0),
                'lucro_obras_total' => (float)($obrasRow['lucro_total'] ?? 0),
                'propostas_emitidas' => $totProp,
                'propostas_aprovadas' => $aprovProp,
                'taxa_conversao_pct' => $taxaConv,
                'valor_propostas_aprovadas' => (float)($propRow['valor_aprovado'] ?? 0),
            ],
            'series' => [
                'recebido_vs_pago_12m' => $serieRecPag,
                'fluxo_12m' => $serieFluxo,
                'faturamento_vs_propostas_12m' => $serieFatProp,
                'top_obras_resultado' => $topObras,
            ],
        ];
    }

    private function getSerieRecebidoVsPago12m(string $serieIni, string $serieFim, bool $incluirArquivo): array
    {
        $arq = self::arqClause($incluirArquivo);

        $stRec = $this->pdo->prepare("
            SELECT ym, ROUND(COALESCE(SUM(val), 0), 2) AS recebido
            FROM (
                SELECT DATE_FORMAT(datapgto, '%Y-%m') AS ym,
                       COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0) AS val
                FROM fin_contas_receber
                WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
                  AND datapgto >= :ini AND datapgto <= :fim
                {$arq}
            ) b
            GROUP BY ym
        ");
        $stRec->execute([':ini' => $serieIni, ':fim' => $serieFim]);

        $stPag = $this->pdo->prepare("
            SELECT ym, ROUND(COALESCE(SUM(val), 0), 2) AS pago
            FROM (
                SELECT DATE_FORMAT(datapgto, '%Y-%m') AS ym,
                       COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0) AS val
                FROM fin_contas_pagar
                WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
                  AND datapgto >= :ini1 AND datapgto <= :fim1
                UNION ALL
                SELECT DATE_FORMAT(datapagamento, '%Y-%m') AS ym,
                       COALESCE(NULLIF(valorpago, 0), COALESCE(valor, 0)) AS val
                FROM fin_despesas_fixas
                WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
                  AND datapagamento >= :ini2 AND datapagamento <= :fim2
            ) b
            GROUP BY ym
        ");
        $stPag->execute([':ini1' => $serieIni, ':fim1' => $serieFim, ':ini2' => $serieIni, ':fim2' => $serieFim]);

        $map = $this->buildMonthSkeleton($serieIni, $serieFim, ['recebido' => 0.0, 'pago' => 0.0]);
        foreach ($stRec->fetchAll() as $r) {
            if (isset($map[$r['ym']])) {
                $map[$r['ym']]['recebido'] = (float)$r['recebido'];
            }
        }
        foreach ($stPag->fetchAll() as $r) {
            if (isset($map[$r['ym']])) {
                $map[$r['ym']]['pago'] = (float)$r['pago'];
            }
        }
        return array_values($map);
    }

    private function getSerieFluxo12m(string $serieIni, string $serieFim): array
    {
        $st = $this->pdo->prepare("
            SELECT
                ym,
                ROUND(COALESCE(SUM(entrada), 0), 2) AS entradas,
                ROUND(COALESCE(SUM(saida), 0), 2) AS saidas
            FROM (
                SELECT DATE_FORMAT(data, '%Y-%m') AS ym, COALESCE(entrada, 0) AS entrada, COALESCE(saida, 0) AS saida
                FROM fin_fluxo_caixa
                WHERE data >= :ini AND data <= :fim
            ) b
            GROUP BY ym
            ORDER BY ym
        ");
        $st->execute([':ini' => $serieIni, ':fim' => $serieFim]);
        $map = $this->buildMonthSkeleton($serieIni, $serieFim, ['entradas' => 0.0, 'saidas' => 0.0]);
        foreach ($st->fetchAll() as $r) {
            if (isset($map[$r['ym']])) {
                $map[$r['ym']]['entradas'] = (float)$r['entradas'];
                $map[$r['ym']]['saidas'] = (float)$r['saidas'];
            }
        }
        return array_values($map);
    }

    private function getSerieFaturamentoVsPropostas12m(string $serieIni, string $serieFim, bool $incluirArquivo): array
    {
        $arq = self::arqClause($incluirArquivo);

        $stFat = $this->pdo->prepare("
            SELECT ym, ROUND(COALESCE(SUM(val), 0), 2) AS faturado
            FROM (
                SELECT DATE_FORMAT(datafaturamento, '%Y-%m') AS ym,
                       COALESCE(totalbruto, 0)
                         + (COALESCE(acres1,0) + COALESCE(acres2,0) + COALESCE(acres3,0) + COALESCE(acres4,0))
                         - (COALESCE(desc1,0) + COALESCE(desc2,0) + COALESCE(desc3,0) + COALESCE(desc4,0) + COALESCE(desc5,0) + COALESCE(desc6,0)) AS val
                FROM fat_faturamentos
                WHERE datafaturamento >= :ini AND datafaturamento <= :fim
                {$arq}
            ) b
            GROUP BY ym
        ");
        $stFat->execute([':ini' => $serieIni, ':fim' => $serieFim]);

        $stProp = $this->pdo->prepare("
            SELECT ym, ROUND(COALESCE(SUM(val), 0), 2) AS aprovado
            FROM (
                SELECT DATE_FORMAT(data, '%Y-%m') AS ym,
                       COALESCE(NULLIF(valorliquido, 0), valorbruto, 0) AS val
                FROM com_propostas
                WHERE COALESCE(consfinal, 0) = 0
                  AND UPPER(COALESCE(fechado, '')) IN ('AC', 'AS')
                  AND data >= :ini AND data <= :fim
                {$arq}
            ) b
            GROUP BY ym
        ");
        $stProp->execute([':ini' => $serieIni, ':fim' => $serieFim]);

        $map = $this->buildMonthSkeleton($serieIni, $serieFim, ['faturado' => 0.0, 'aprovado' => 0.0]);
        foreach ($stFat->fetchAll() as $r) {
            if (isset($map[$r['ym']])) {
                $map[$r['ym']]['faturado'] = (float)$r['faturado'];
            }
        }
        foreach ($stProp->fetchAll() as $r) {
            if (isset($map[$r['ym']])) {
                $map[$r['ym']]['aprovado'] = (float)$r['aprovado'];
            }
        }
        return array_values($map);
    }

    private function getTopObrasResultado(bool $incluirArquivo, int $limit = 8): array
    {
        $arq = self::arqClause($incluirArquivo);
        $limInt = max(1, min(50, (int)$limit));
        $st = $this->pdo->query("
            SELECT
                codigo,
                COALESCE(NULLIF(TRIM(obra), ''), CONCAT('Obra #', codigo)) AS obra,
                UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO')) AS posicao,
                ROUND(COALESCE(recebtotais, totalpago, 0), 2) AS recebido,
                ROUND(COALESCE(gastostotais, 0), 2) AS gastos,
                ROUND(COALESCE(lucroobra, 0), 2) AS lucro
            FROM obra_fechamentos
            WHERE (COALESCE(recebtotais, 0) > 0 OR COALESCE(gastostotais, 0) > 0 OR COALESCE(totalfaturado, 0) > 0)
            {$arq}
            ORDER BY CASE UPPER(COALESCE(posicao, '')) WHEN 'ANDAMENTO' THEN 0 WHEN 'PARADA' THEN 1 ELSE 2 END,
                     ABS(COALESCE(recebtotais, 0)) DESC, codigo DESC
            LIMIT {$limInt}
        ");
        return $st->fetchAll();
    }

    private function buildMonthSkeleton(string $ini, string $fim, array $defaults): array
    {
        $map = [];
        $cur = (new DateTimeImmutable($ini))->modify('first day of this month');
        $end = (new DateTimeImmutable($fim))->modify('first day of this month');
        while ($cur <= $end) {
            $ym = $cur->format('Y-m');
            $map[$ym] = ['ym' => $ym] + $defaults;
            $cur = $cur->modify('+1 month');
        }
        return $map;
    }

    public function getDataFreshness(): array
    {
        $ultFluxo = $this->pdo->query("SELECT MAX(data) FROM fin_fluxo_caixa")->fetchColumn() ?: null;
        $ultRec = $this->pdo->query("SELECT MAX(datapgto) FROM fin_contas_receber WHERE UPPER(COALESCE(posicao,'')) = 'P'")->fetchColumn() ?: null;
        $ultFat = $this->pdo->query("SELECT MAX(datafaturamento) FROM fat_faturamentos")->fetchColumn() ?: null;

        $datas = array_filter([(string)$ultFluxo, (string)$ultRec, (string)$ultFat]);
        rsort($datas);

        return [
            'ultima_data' => $datas[0] ?? null,
            'ultimo_fluxo' => $ultFluxo,
            'ultimo_pagamento' => $ultRec,
            'ultimo_faturamento' => $ultFat,
            'consultado_em' => date('Y-m-d H:i:s'),
        ];
    }

    // =========================================================================
    // 2. FINANCEIRO — CONTAS A RECEBER, CONTAS A PAGAR & DESPESAS FIXAS
    // =========================================================================
    public function getFinanceiro(string $dataIni, string $dataFim, bool $incluirArquivo): array
    {
        $arq = self::arqClause($incluirArquivo);

        // 2.1 Previsto x Realizado no período (Contas a Receber com vencimento no período)
        $stRecPer = $this->pdo->prepare("
            SELECT
                COUNT(*) AS qtd_titulos,
                ROUND(COALESCE(SUM(COALESCE(valor, 0)), 0), 2) AS previsto,
                ROUND(COALESCE(SUM(CASE
                    WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
                      THEN COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)
                    ELSE COALESCE(totalpago, 0)
                END), 0), 2) AS pago,
                ROUND(COALESCE(SUM(CASE
                    WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
                      THEN GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))
                    ELSE 0
                END), 0), 2) AS em_aberto
            FROM fin_contas_receber
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) NOT IN ('C', 'X')
              AND vencimento >= :ini AND vencimento <= :fim
            {$arq}
        ");
        $stRecPer->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $recPer = $stRecPer->fetch() ?: [];

        // 2.2 Carteira total a receber em aberto (todas as datas)
        $recCart = $this->pdo->query("
            SELECT
                COUNT(*) AS qtd_abertos,
                ROUND(COALESCE(SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))), 0), 2) AS total_aberto,
                SUM(CASE WHEN vencimento < CURDATE() THEN 1 ELSE 0 END) AS qtd_vencidos,
                ROUND(COALESCE(SUM(CASE WHEN vencimento < CURDATE() THEN GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0)) ELSE 0 END), 0), 2) AS total_vencido
            FROM fin_contas_receber
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
            {$arq}
        ")->fetch() ?: [];

        // 2.3 Contas a Pagar no período + Carteira total a pagar
        $stPagPer = $this->pdo->prepare("
            SELECT
                COUNT(*) AS qtd_titulos,
                ROUND(COALESCE(SUM(COALESCE(valor, 0)), 0), 2) AS previsto,
                ROUND(COALESCE(SUM(CASE
                    WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
                      THEN COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)
                    ELSE COALESCE(totalpago, 0)
                END), 0), 2) AS pago,
                ROUND(COALESCE(SUM(CASE
                    WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
                      THEN GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))
                    ELSE 0
                END), 0), 2) AS em_aberto
            FROM fin_contas_pagar
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) NOT IN ('C', 'X')
              AND vencimento >= :ini AND vencimento <= :fim
        ");
        $stPagPer->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $pagPer = $stPagPer->fetch() ?: [];

        $pagCart = $this->pdo->query("
            SELECT
                COUNT(*) AS qtd_abertos,
                ROUND(COALESCE(SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))), 0), 2) AS total_aberto,
                SUM(CASE WHEN vencimento < CURDATE() THEN 1 ELSE 0 END) AS qtd_vencidos,
                ROUND(COALESCE(SUM(CASE WHEN vencimento < CURDATE() THEN GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0)) ELSE 0 END), 0), 2) AS total_vencido
            FROM fin_contas_pagar
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
        ")->fetch() ?: [];

        // 2.4 Despesas Fixas no período
        $stFixPer = $this->pdo->prepare("
            SELECT
                COUNT(*) AS qtd_total,
                SUM(CASE WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P' THEN 1 ELSE 0 END) AS qtd_pagas,
                SUM(CASE WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A' THEN 1 ELSE 0 END) AS qtd_abertas,
                ROUND(COALESCE(SUM(COALESCE(valor, 0)), 0), 2) AS valor_previsto,
                ROUND(COALESCE(SUM(CASE WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P' THEN COALESCE(NULLIF(valorpago, 0), COALESCE(valor, 0)) ELSE 0 END), 0), 2) AS valor_pago,
                ROUND(COALESCE(SUM(CASE WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A' THEN COALESCE(valor, 0) ELSE 0 END), 0), 2) AS valor_aberto
            FROM fin_despesas_fixas
            WHERE vencimento >= :ini AND vencimento <= :fim
        ");
        $stFixPer->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $fixPer = $stFixPer->fetch() ?: [];

        // 2.5 Aging Contas a Receber e Contas a Pagar
        $agingReceber = $this->getAgingTabela('fin_contas_receber', $arq);
        $agingPagar = $this->getAgingTabela('fin_contas_pagar', '');

        // 2.6 Recebimentos por Local / Banco (período por datapgto)
        $stLoc = $this->pdo->prepare("
            SELECT
                COALESCE(NULLIF(TRIM(local), ''), 'Não informado') AS local_cobranca,
                COUNT(*) AS qtd,
                ROUND(COALESCE(SUM(COALESCE(juros, 0)), 0), 2) AS total_juros,
                ROUND(COALESCE(SUM(COALESCE(desconto, 0)), 0), 2) AS total_desconto,
                ROUND(COALESCE(SUM(COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)), 0), 2) AS total_pago
            FROM fin_contas_receber
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
              AND datapgto >= :ini AND datapgto <= :fim
            {$arq}
            GROUP BY COALESCE(NULLIF(TRIM(local), ''), 'Não informado')
            ORDER BY total_pago DESC
            LIMIT 12
        ");
        $stLoc->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $porLocal = $stLoc->fetchAll();

        // 2.7 Pagamentos por Forma de Pagamento (período por datapgto)
        $stForma = $this->pdo->prepare("
            SELECT
                COALESCE(NULLIF(TRIM(formapgto), ''), 'Não informada') AS forma_pagamento,
                COUNT(*) AS qtd,
                ROUND(COALESCE(SUM(COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)), 0), 2) AS total_pago
            FROM fin_contas_pagar
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
              AND datapgto >= :ini AND datapgto <= :fim
            GROUP BY COALESCE(NULLIF(TRIM(formapgto), ''), 'Não informada')
            ORDER BY total_pago DESC
            LIMIT 12
        ");
        $stForma->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $porFormaPagar = $stForma->fetchAll();

        // 2.8 Top 15 Clientes Inadimplentes (títulos vencidos em aberto)
        $topInad = $this->pdo->query("
            SELECT
                COALESCE(NULLIF(TRIM(razaosocial), ''), 'Cliente não identificado') AS cliente,
                COUNT(*) AS qtd_titulos,
                MIN(vencimento) AS vencimento_mais_antigo,
                MAX(DATEDIFF(CURDATE(), vencimento)) AS maior_atraso_dias,
                ROUND(COALESCE(SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))), 0), 2) AS valor_vencido
            FROM fin_contas_receber
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
              AND vencimento < CURDATE()
            {$arq}
            GROUP BY COALESCE(NULLIF(TRIM(razaosocial), ''), 'Cliente não identificado')
            ORDER BY valor_vencido DESC
            LIMIT 15
        ")->fetchAll();

        // 2.9 Lista de Despesas Fixas do período (ou mais recentes)
        $stFixLista = $this->pdo->prepare("
            SELECT
                coddespfixa,
                COALESCE(descricao, '') AS descricao,
                COALESCE(mes, '') AS mes,
                vencimento,
                datapagamento,
                ROUND(COALESCE(valor, 0), 2) AS valor,
                ROUND(COALESCE(valorpago, 0), 2) AS valorpago,
                UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) AS posicao
            FROM fin_despesas_fixas
            WHERE vencimento >= :ini AND vencimento <= :fim
            ORDER BY vencimento ASC, coddespfixa DESC
            LIMIT 120
        ");
        $stFixLista->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $despesasFixas = $stFixLista->fetchAll();

        $prevRec = (float)($recPer['previsto'] ?? 0);
        $pagoRec = (float)($recPer['pago'] ?? 0);
        $taxaRec = $prevRec > 0 ? round(($pagoRec / $prevRec) * 100, 1) : 0.0;

        return [
            'resumo' => [
                'receber_previsto_periodo' => $prevRec,
                'receber_pago_periodo' => $pagoRec,
                'receber_aberto_periodo' => (float)($recPer['em_aberto'] ?? 0),
                'receber_taxa_pct' => $taxaRec,
                'receber_carteira_aberta' => (float)($recCart['total_aberto'] ?? 0),
                'receber_carteira_qtd' => (int)($recCart['qtd_abertos'] ?? 0),
                'receber_vencido_valor' => (float)($recCart['total_vencido'] ?? 0),
                'receber_vencido_qtd' => (int)($recCart['qtd_vencidos'] ?? 0),

                'pagar_previsto_periodo' => (float)($pagPer['previsto'] ?? 0),
                'pagar_pago_periodo' => (float)($pagPer['pago'] ?? 0),
                'pagar_aberto_periodo' => (float)($pagPer['em_aberto'] ?? 0),
                'pagar_carteira_aberta' => (float)($pagCart['total_aberto'] ?? 0),
                'pagar_carteira_qtd' => (int)($pagCart['qtd_abertos'] ?? 0),
                'pagar_vencido_valor' => (float)($pagCart['total_vencido'] ?? 0),
                'pagar_vencido_qtd' => (int)($pagCart['qtd_vencidos'] ?? 0),

                'fixas_previsto' => (float)($fixPer['valor_previsto'] ?? 0),
                'fixas_pago' => (float)($fixPer['valor_pago'] ?? 0),
                'fixas_aberto' => (float)($fixPer['valor_aberto'] ?? 0),
                'fixas_qtd_abertas' => (int)($fixPer['qtd_abertas'] ?? 0),
            ],
            'aging_receber' => $agingReceber,
            'aging_pagar' => $agingPagar,
            'recebimentos_por_local' => $porLocal,
            'pagamentos_por_forma' => $porFormaPagar,
            'top_inadimplentes' => $topInad,
            'despesas_fixas' => $despesasFixas,
        ];
    }

    private function getAgingTabela(string $table, string $extraWhere): array
    {
        if (!in_array($table, ['fin_contas_receber', 'fin_contas_pagar'], true)) {
            return [];
        }
        $sql = "
            SELECT
                ordem,
                faixa,
                COUNT(*) AS qtd,
                ROUND(COALESCE(SUM(saldo), 0), 2) AS valor
            FROM (
                SELECT
                    GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0)) AS saldo,
                    CASE
                        WHEN vencimento >= CURDATE() OR vencimento IS NULL THEN 1
                        WHEN DATEDIFF(CURDATE(), vencimento) BETWEEN 1 AND 30 THEN 2
                        WHEN DATEDIFF(CURDATE(), vencimento) BETWEEN 31 AND 60 THEN 3
                        WHEN DATEDIFF(CURDATE(), vencimento) BETWEEN 61 AND 90 THEN 4
                        WHEN DATEDIFF(CURDATE(), vencimento) BETWEEN 91 AND 180 THEN 5
                        ELSE 6
                    END AS ordem,
                    CASE
                        WHEN vencimento >= CURDATE() OR vencimento IS NULL THEN 'A vencer'
                        WHEN DATEDIFF(CURDATE(), vencimento) BETWEEN 1 AND 30 THEN '1 a 30 dias'
                        WHEN DATEDIFF(CURDATE(), vencimento) BETWEEN 31 AND 60 THEN '31 a 60 dias'
                        WHEN DATEDIFF(CURDATE(), vencimento) BETWEEN 61 AND 90 THEN '61 a 90 dias'
                        WHEN DATEDIFF(CURDATE(), vencimento) BETWEEN 91 AND 180 THEN '91 a 180 dias'
                        ELSE 'Acima de 180 dias'
                    END AS faixa
                FROM {$table}
                WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
                {$extraWhere}
            ) base
            GROUP BY ordem, faixa
            ORDER BY ordem
        ";
        return $this->pdo->query($sql)->fetchAll();
    }

    /**
     * Pesquisa paginada de títulos (Contas a Receber ou Contas a Pagar).
     */
    public function pesquisarTitulos(
        string $tipoCarteira, // 'RECEBER' ou 'PAGAR'
        string $dataIni,
        string $dataFim,
        bool $incluirArquivo,
        bool $porPagamento = false,
        string $status = '',
        string $busca = '',
        int $limite = 150
    ): array {
        $isPagar = strtoupper(trim($tipoCarteira)) === 'PAGAR';
        $table = $isPagar ? 'fin_contas_pagar' : 'fin_contas_receber';
        $arq = $isPagar ? '' : self::arqClause($incluirArquivo);
        $colData = $porPagamento ? 'datapgto' : 'vencimento';
        $colForma = $isPagar ? "COALESCE(NULLIF(TRIM(formapgto), ''), '-')" : "'-'";

        $where = ["{$colData} >= :ini", "{$colData} <= :fim"];
        $params = [':ini' => $dataIni, ':fim' => $dataFim];

        $st = strtoupper(trim($status));
        if ($st === 'A') {
            $where[] = "UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'";
        } elseif ($st === 'VENCIDOS') {
            $where[] = "UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A' AND vencimento < CURDATE()";
        } elseif ($st === 'P') {
            $where[] = "UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'";
        } elseif ($st === 'C') {
            $where[] = "UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) IN ('C', 'X')";
        }

        $b = trim($busca);
        if ($b !== '') {
            $where[] = "(razaosocial LIKE :b1 OR dupnumero LIKE :b2 OR local LIKE :b3 OR obs LIKE :b4 OR codpedido2 LIKE :b5)";
            $like = "%{$b}%";
            $params[':b1'] = $like;
            $params[':b2'] = $like;
            $params[':b3'] = $like;
            $params[':b4'] = $like;
            $params[':b5'] = $like;
        }

        $limite = max(10, min(1500, $limite));

        $sql = "
            SELECT
                codigodup,
                COALESCE(NULLIF(TRIM(dupnumero), ''), CAST(codigodup AS CHAR)) AS dupnumero,
                COALESCE(codpedido2, '') AS codpedido2,
                COALESCE(razaosocial, '') AS razaosocial,
                parcelamento,
                vencimento,
                datapgto,
                ROUND(COALESCE(valor, 0), 2) AS valor,
                ROUND(COALESCE(juros, 0), 2) AS juros,
                ROUND(COALESCE(desconto, 0), 2) AS desconto,
                ROUND(CASE
                    WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
                      THEN COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)
                    ELSE COALESCE(totalpago, 0)
                END, 2) AS totalpago,
                ROUND(CASE
                    WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) IN ('P', 'C', 'X') THEN 0
                    ELSE GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))
                END, 2) AS faltapagar,
                UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) AS posicao,
                COALESCE(NULLIF(TRIM(local), ''), '-') AS local,
                {$colForma} AS formapgto,
                COALESCE(obs, '') AS obs
            FROM {$table}
            WHERE " . implode(' AND ', $where) . " {$arq}
            ORDER BY {$colData} DESC, codigodup DESC
            LIMIT {$limite}
        ";

        $stmt = $this->pdo->prepare($sql);
        $stmt->execute($params);
        return $stmt->fetchAll();
    }

    // =========================================================================
    // 3. FLUXO DE CAIXA & PROJEÇÃO FUTURA (30 / 60 / 90 / 180 DIAS)
    // =========================================================================
    public function getFluxoCaixa(
        string $dataIni,
        string $dataFim,
        string $tipoFiltro = '',
        string $busca = '',
        int $horizonteDias = 90
    ): array {
        $horizonteDias = in_array($horizonteDias, [30, 60, 90, 180], true) ? $horizonteDias : 90;

        // 3.1 Saldo Anterior ao período e Saldo Atual Total
        $stAnt = $this->pdo->prepare("
            SELECT ROUND(COALESCE(SUM(COALESCE(entrada, 0) - COALESCE(saida, 0)), 0), 2)
            FROM fin_fluxo_caixa
            WHERE data < :ini
        ");
        $stAnt->execute([':ini' => $dataIni]);
        $saldoAnterior = (float)($stAnt->fetchColumn() ?: 0);

        $saldoAtualTotal = (float)($this->pdo->query("
            SELECT ROUND(COALESCE(SUM(COALESCE(entrada, 0) - COALESCE(saida, 0)), 0), 2)
            FROM fin_fluxo_caixa
        ")->fetchColumn() ?: 0);

        // 3.2 Movimentos do período (ordem cronológica p/ recálculo exato do saldo acumulado!)
        $where = ['data >= :ini', 'data <= :fim'];
        $params = [':ini' => $dataIni, ':fim' => $dataFim];

        $tf = strtoupper(trim($tipoFiltro));
        if ($tf === 'ENTRADAS') {
            $where[] = 'COALESCE(entrada, 0) > 0';
        } elseif ($tf === 'SAIDAS') {
            $where[] = 'COALESCE(saida, 0) > 0';
        } elseif (in_array($tf, ['DUPREC', 'DUPPAG', 'DESPFIX', 'MANUAL'], true)) {
            $where[] = "UPPER(COALESCE(NULLIF(TRIM(tipocontrole), ''), 'MANUAL')) = :tipo";
            $params[':tipo'] = $tf;
        }

        $b = trim($busca);
        if ($b !== '') {
            $where[] = '(descricao LIKE :b1 OR obs LIKE :b2 OR codfunc LIKE :b3)';
            $like = "%{$b}%";
            $params[':b1'] = $like;
            $params[':b2'] = $like;
            $params[':b3'] = $like;
        }

        $stMov = $this->pdo->prepare("
            SELECT
                codfluxo,
                data,
                COALESCE(periodo, '') AS periodo,
                COALESCE(descricao, '') AS descricao,
                COALESCE(codfunc, '') AS usuario,
                ROUND(COALESCE(entrada, 0), 2) AS entrada,
                ROUND(COALESCE(saida, 0), 2) AS saida,
                COALESCE(obs, '') AS obs,
                UPPER(COALESCE(NULLIF(TRIM(tipocontrole), ''), 'MANUAL')) AS tipocontrole
            FROM fin_fluxo_caixa
            WHERE " . implode(' AND ', $where) . "
            ORDER BY data ASC, codfluxo ASC
            LIMIT 800
        ");
        $stMov->execute($params);
        $rawMovs = $stMov->fetchAll();

        $running = $saldoAnterior;
        $totEnt = 0.0;
        $totSai = 0.0;
        $movimentos = [];
        foreach ($rawMovs as $m) {
            $ent = (float)$m['entrada'];
            $sai = (float)$m['saida'];
            $totEnt += $ent;
            $totSai += $sai;
            $running = round($running + $ent - $sai, 2);
            $m['saldo_posterior'] = $running;
            $movimentos[] = $m;
        }
        // Para leitura rápida na tela, exibe mais recentes primeiro preservando saldo calculado
        $movimentos = array_reverse($movimentos);

        // 3.3 Composição por origem no período
        $stOrig = $this->pdo->prepare("
            SELECT
                origem,
                COUNT(*) AS qtd,
                ROUND(COALESCE(SUM(entrada), 0), 2) AS entradas,
                ROUND(COALESCE(SUM(saida), 0), 2) AS saidas
            FROM (
                SELECT
                    UPPER(COALESCE(NULLIF(TRIM(tipocontrole), ''), 'MANUAL')) AS origem,
                    COALESCE(entrada, 0) AS entrada,
                    COALESCE(saida, 0) AS saida
                FROM fin_fluxo_caixa
                WHERE data >= :ini AND data <= :fim
            ) base
            GROUP BY origem
            ORDER BY SUM(entrada + saida) DESC
        ");
        $stOrig->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $porOrigem = $stOrig->fetchAll();

        // 3.4 Projeção de Caixa Futura (espelho de FinanceiroRepository.CalcularProjecaoCaixaAsync)
        $projecao = $this->calcularProjecaoCaixa($saldoAtualTotal, $horizonteDias);

        // 3.5 Fechamentos Diários e Mensais
        $fechDiarios = $this->pdo->query("
            SELECT
                codfechacaixa,
                data,
                ROUND(COALESCE(saldoanterior, 0), 2) AS saldoanterior,
                ROUND(COALESCE(entradas, 0), 2) AS entradas,
                ROUND(COALESCE(saidas, 0), 2) AS saidas,
                ROUND(COALESCE(saldoposterior, 0), 2) AS saldoposterior,
                COALESCE(codusuario, '') AS codusuario,
                COALESCE(obs, '') AS obs
            FROM fin_fluxo_fechamentos
            ORDER BY data DESC, codfechacaixa DESC
            LIMIT 40
        ")->fetchAll();

        $fechMensais = $this->pdo->query("
            SELECT
                codmesfluxo,
                datainicial,
                datafinal,
                ROUND(COALESCE(saldomesanterior, 0), 2) AS saldomesanterior,
                ROUND(COALESCE(entradas, 0), 2) AS entradas,
                ROUND(COALESCE(saidas, 0), 2) AS saidas,
                ROUND(COALESCE(saldomes, 0), 2) AS saldomes
            FROM fin_fluxo_mensal
            ORDER BY datafinal DESC, codmesfluxo DESC
            LIMIT 24
        ")->fetchAll();

        return [
            'resumo' => [
                'saldo_anterior' => $saldoAnterior,
                'entradas_periodo' => round($totEnt, 2),
                'saidas_periodo' => round($totSai, 2),
                'saldo_final_periodo' => round($saldoAnterior + $totEnt - $totSai, 2),
                'saldo_atual_total' => $saldoAtualTotal,
                'qtd_movimentos' => count($movimentos),
            ],
            'por_origem' => $porOrigem,
            'projecao' => $projecao,
            'movimentos' => $movimentos,
            'fechamentos_diarios' => $fechDiarios,
            'fechamentos_mensais' => $fechMensais,
        ];
    }

    private function calcularProjecaoCaixa(float $saldoAtual, int $horizonteDias): array
    {
        $hoje = (new DateTimeImmutable('today'))->format('Y-m-d');
        $limite = (new DateTimeImmutable('today'))->modify("+{$horizonteDias} days")->format('Y-m-d');

        $stRec = $this->pdo->prepare("
            SELECT vencimento AS dt,
                   ROUND(COALESCE(SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))), 0), 2) AS val,
                   COUNT(*) AS qtd
            FROM fin_contas_receber
            WHERE COALESCE(origem_arquivo, 0) = 0
              AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
              AND vencimento >= :hoje AND vencimento <= :lim
            GROUP BY vencimento
        ");
        $stRec->execute([':hoje' => $hoje, ':lim' => $limite]);

        $stPag = $this->pdo->prepare("
            SELECT vencimento AS dt,
                   ROUND(COALESCE(SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))), 0), 2) AS val,
                   COUNT(*) AS qtd
            FROM fin_contas_pagar
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
              AND vencimento >= :hoje AND vencimento <= :lim
            GROUP BY vencimento
        ");
        $stPag->execute([':hoje' => $hoje, ':lim' => $limite]);

        $stFix = $this->pdo->prepare("
            SELECT vencimento AS dt,
                   ROUND(COALESCE(SUM(COALESCE(valor, 0)), 0), 2) AS val,
                   COUNT(*) AS qtd
            FROM fin_despesas_fixas
            WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
              AND vencimento >= :hoje AND vencimento <= :lim
            GROUP BY vencimento
        ");
        $stFix->execute([':hoje' => $hoje, ':lim' => $limite]);

        $mapa = [];
        $ensure = static function (array &$m, string $dt): void {
            if (!isset($m[$dt])) {
                $m[$dt] = ['data' => $dt, 'entradas' => 0.0, 'saidas' => 0.0, 'detalhes' => []];
            }
        };

        foreach ($stRec->fetchAll() as $r) {
            $ensure($mapa, $r['dt']);
            $mapa[$r['dt']]['entradas'] += (float)$r['val'];
            $mapa[$r['dt']]['detalhes'][] = ((int)$r['qtd']) . ' rec.';
        }
        foreach ($stPag->fetchAll() as $p) {
            $ensure($mapa, $p['dt']);
            $mapa[$p['dt']]['saidas'] += (float)$p['val'];
            $mapa[$p['dt']]['detalhes'][] = ((int)$p['qtd']) . ' pag.';
        }
        foreach ($stFix->fetchAll() as $f) {
            $ensure($mapa, $f['dt']);
            $mapa[$f['dt']]['saidas'] += (float)$f['val'];
            $mapa[$f['dt']]['detalhes'][] = ((int)$f['qtd']) . ' desp.fixa';
        }

        ksort($mapa);

        $running = $saldoAtual;
        $totEnt = 0.0;
        $totSai = 0.0;
        $menorSaldo = $saldoAtual;
        $dataMenorSaldo = $hoje;
        $itens = [];

        foreach ($mapa as $row) {
            $ent = round($row['entradas'], 2);
            $sai = round($row['saidas'], 2);
            $totEnt += $ent;
            $totSai += $sai;
            $running = round($running + $ent - $sai, 2);
            if ($running < $menorSaldo) {
                $menorSaldo = $running;
                $dataMenorSaldo = $row['data'];
            }
            $itens[] = [
                'data' => $row['data'],
                'entradas' => $ent,
                'saidas' => $sai,
                'saldo_projetado' => $running,
                'detalhes' => implode(' | ', $row['detalhes']),
            ];
        }

        return [
            'horizonte_dias' => $horizonteDias,
            'saldo_inicial' => $saldoAtual,
            'entradas_previstas' => round($totEnt, 2),
            'saidas_previstas' => round($totSai, 2),
            'saldo_final_projetado' => $running,
            'menor_saldo' => $menorSaldo,
            'data_menor_saldo' => $dataMenorSaldo,
            'alerta_negativo' => ($menorSaldo < 0),
            'itens' => $itens,
        ];
    }

    // =========================================================================
    // 4. OBRAS, FECHAMENTO & LUCRATIVIDADE (ETAPA 4 & 6)
    // =========================================================================
    public function getObras(
        string $dataIni,
        string $dataFim,
        bool $incluirArquivo,
        string $posicao = '',
        string $busca = '',
        ?int $obraId = null
    ): array {
        $arq = self::arqClause($incluirArquivo);

        $where = ['1=1'];
        $params = [];

        $pos = strtoupper(trim($posicao));
        if (in_array($pos, ['ANDAMENTO', 'PARADA', 'FECHADA'], true)) {
            $where[] = "UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO')) = :pos";
            $params[':pos'] = $pos;
        }

        $b = trim($busca);
        if ($b !== '') {
            $where[] = '(obra LIKE :b1 OR endereco LIKE :b2 OR CAST(codigo AS CHAR) = :b3)';
            $params[':b1'] = "%{$b}%";
            $params[':b2'] = "%{$b}%";
            $params[':b3'] = $b;
        }

        $st = $this->pdo->prepare("
            SELECT
                codigo,
                COALESCE(NULLIF(TRIM(obra), ''), CONCAT('Obra #', codigo)) AS obra,
                COALESCE(endereco, '') AS endereco,
                datainicio,
                datatermino,
                UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO')) AS posicao,
                ROUND(COALESCE(previsao, 0), 2) AS previsao_m2,
                ROUND(COALESCE(metragemfinal, 0), 2) AS metragem_final,
                ROUND(COALESCE(consumomat, 0), 2) AS consumo_kg,
                ROUND(COALESCE(kgrm2, 0), 2) AS kgrm2,
                ROUND(COALESCE(totalhorashomem, 0), 2) AS horas_homem,
                ROUND(COALESCE(prodm2hora, 0), 2) AS prod_m2_hora,
                ROUND(COALESCE(valortotalprevisto, 0), 2) AS valor_previsto,
                ROUND(COALESCE(totalfaturado, 0), 2) AS total_faturado,
                ROUND(COALESCE(totalpago, recebtotais, 0), 2) AS total_recebido,
                ROUND(COALESCE(totalgastomatprima, 0), 2) AS custo_mp,
                ROUND(COALESCE(salariobase, 0), 2) AS salario_base,
                ROUND(COALESCE(salarioencargos, 0), 2) AS salario_encargos,
                ROUND(COALESCE(totalhorasrs, 0), 2) AS custo_mo,
                ROUND(COALESCE(gastostotais, 0), 2) AS gastos_totais,
                ROUND(COALESCE(lucroobra, 0), 2) AS lucro_caixa,
                ROUND(COALESCE(totalfaturado, 0) - COALESCE(gastostotais, 0), 2) AS lucro_competencia,
                ROUND(COALESCE(porcmedido, 0), 1) AS porc_medido,
                ROUND(COALESCE(porcfaturado, 0), 1) AS porc_faturado,
                ROUND(COALESCE(porcpago, 0), 1) AS porc_pago
            FROM obra_fechamentos
            WHERE " . implode(' AND ', $where) . " {$arq}
            ORDER BY CASE UPPER(COALESCE(posicao, '')) WHEN 'ANDAMENTO' THEN 0 WHEN 'PARADA' THEN 1 ELSE 2 END,
                     COALESCE(datatermino, datainicio) DESC, codigo DESC
            LIMIT 250
        ");
        $st->execute($params);
        $obras = $st->fetchAll();

        $totPrev = 0.0;
        $totFat = 0.0;
        $totRec = 0.0;
        $totGastos = 0.0;
        $totMp = 0.0;
        $totMoBase = 0.0;
        $totMoEnc = 0.0;
        $totLucro = 0.0;
        $qtdAnd = 0;
        $qtdPar = 0;
        $qtdFec = 0;
        $qtdLucro = 0;
        $qtdAReceber = 0;
        $qtdPrejuizo = 0;

        foreach ($obras as &$o) {
            $rec = (float)$o['total_recebido'];
            $fat = (float)$o['total_faturado'];
            $gast = (float)$o['gastos_totais'];
            $luc = (float)$o['lucro_caixa'];
            $lucComp = (float)$o['lucro_competencia'];

            $o['margem_caixa_pct'] = $rec > 0 ? round(($luc / $rec) * 100, 1) : 0.0;
            $o['margem_comp_pct'] = $fat > 0 ? round(($lucComp / $fat) * 100, 1) : 0.0;

            if ($luc > 0) {
                $o['diagnostico'] = 'LUCRO';
                $qtdLucro++;
            } elseif ($lucComp > 0 && $fat > $rec) {
                $o['diagnostico'] = 'A RECEBER';
                $qtdAReceber++;
            } else {
                $o['diagnostico'] = 'PREJUÍZO';
                $qtdPrejuizo++;
            }

            if ($o['posicao'] === 'ANDAMENTO') {
                $qtdAnd++;
            } elseif ($o['posicao'] === 'PARADA') {
                $qtdPar++;
            } else {
                $qtdFec++;
            }

            $totPrev += (float)$o['valor_previsto'];
            $totFat += $fat;
            $totRec += $rec;
            $totGastos += $gast;
            $totMp += (float)$o['custo_mp'];
            $totMoBase += (float)$o['salario_base'];
            $totMoEnc += (float)$o['salario_encargos'];
            $totLucro += $luc;
        }
        unset($o);

        // Seleciona obra para DRE detalhado
        $selectedId = $obraId;
        if (($selectedId === null || $selectedId <= 0) && count($obras) > 0) {
            $selectedId = (int)$obras[0]['codigo'];
        }
        $obraDetalhe = ($selectedId !== null && $selectedId > 0) ? $this->getObraDetalhe($selectedId) : null;

        // Medições pendentes de faturamento
        $medPendentes = $this->pdo->query("
            SELECT
                m.codigo,
                m.data,
                m.mednumero,
                ROUND(COALESCE(m.quantm2total, 0), 2) AS quantm2total,
                COALESCE(NULLIF(TRIM(m.faturada), ''), 'NÃO FATURADA') AS faturada,
                COALESCE(p.propn, '') AS propn,
                COALESCE(p.obra, '') AS obra,
                COALESCE(p.razaosocial, '') AS cliente
            FROM obra_medicoes m
            LEFT JOIN com_pedidos p ON p.codigo = m.codproposta
            WHERE UPPER(COALESCE(NULLIF(TRIM(m.faturada), ''), 'NÃO FATURADA')) NOT LIKE 'FATURAD%'
            " . self::arqClause($incluirArquivo, 'm') . "
            ORDER BY m.data DESC, m.codigo DESC
            LIMIT 40
        ")->fetchAll();

        // Plano de faturamento em aberto no período/futuro
        $stPlano = $this->pdo->prepare("
            SELECT
                codigodup,
                codigopedido,
                COALESCE(dupnumero, '') AS dupnumero,
                COALESCE(razaosocial, '') AS razaosocial,
                vencimento,
                ROUND(COALESCE(valor, 0), 2) AS valor,
                UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) AS posicao,
                COALESCE(obs, '') AS obs
            FROM fin_plano_faturamento
            WHERE vencimento >= :ini AND vencimento <= :fim
            ORDER BY vencimento ASC, codigodup ASC
            LIMIT 60
        ");
        $stPlano->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $planoFat = $stPlano->fetchAll();

        // Empreiteiros no período
        $stEmp = $this->pdo->prepare("
            SELECT
                codigo,
                data,
                COALESCE(propostan, '') AS propostan,
                COALESCE(obra, '') AS obra,
                COALESCE(empresa, '') AS empresa,
                ROUND(COALESCE(valortotalgeral, 0), 2) AS valor_total
            FROM obra_empreiteiros
            WHERE data >= :ini AND data <= :fim
            ORDER BY data DESC, codigo DESC
            LIMIT 40
        ");
        $stEmp->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $empreiteiros = $stEmp->fetchAll();

        return [
            'resumo' => [
                'total_obras' => count($obras),
                'andamento' => $qtdAnd,
                'paradas' => $qtdPar,
                'fechadas' => $qtdFec,
                'diag_lucro' => $qtdLucro,
                'diag_areceber' => $qtdAReceber,
                'diag_prejuizo' => $qtdPrejuizo,
                'valor_previsto' => round($totPrev, 2),
                'total_faturado' => round($totFat, 2),
                'total_recebido' => round($totRec, 2),
                'gastos_totais' => round($totGastos, 2),
                'lucro_total' => round($totLucro, 2),
                'margem_media_pct' => $totRec > 0 ? round(($totLucro / $totRec) * 100, 1) : 0.0,
            ],
            'composicao_custos' => [
                ['label' => 'Matéria-Prima / Revest.', 'valor' => round($totMp, 2)],
                ['label' => 'Mão de Obra (Salário Base)', 'valor' => round($totMoBase, 2)],
                ['label' => 'Encargos Trabalhistas', 'valor' => round($totMoEnc, 2)],
                ['label' => 'Outros / Empreiteiros', 'valor' => round(max(0.0, $totGastos - ($totMp + $totMoBase + $totMoEnc)), 2)],
            ],
            'obras' => $obras,
            'obra_selecionada_id' => $selectedId,
            'obra_detalhe' => $obraDetalhe,
            'medicoes_pendentes' => $medPendentes,
            'plano_faturamento' => $planoFat,
            'empreiteiros' => $empreiteiros,
        ];
    }

    public function getObraDetalhe(int $codObra): ?array
    {
        $st = $this->pdo->prepare("
            SELECT
                codigo,
                COALESCE(NULLIF(TRIM(obra), ''), CONCAT('Obra #', codigo)) AS obra,
                COALESCE(endereco, '') AS endereco,
                datainicio,
                datatermino,
                UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO')) AS posicao,
                ROUND(COALESCE(previsao, 0), 2) AS previsao_m2,
                ROUND(COALESCE(metragemfinal, 0), 2) AS metragem_final,
                ROUND(COALESCE(consumomat, 0), 2) AS consumo_kg,
                ROUND(COALESCE(kgrm2, 0), 2) AS kgrm2,
                ROUND(COALESCE(totalhorashomem, 0), 2) AS horas_homem,
                ROUND(COALESCE(prodm2hora, 0), 2) AS prod_m2_hora,
                ROUND(COALESCE(prodm2dia, 0), 2) AS prod_m2_dia,
                ROUND(COALESCE(valortotalprevisto, 0), 2) AS valor_previsto,
                ROUND(COALESCE(totalfaturado, 0), 2) AS total_faturado,
                ROUND(COALESCE(totalpago, recebtotais, 0), 2) AS total_recebido,
                ROUND(COALESCE(totalgastomatprima, 0), 2) AS custo_mp,
                ROUND(COALESCE(salariobase, 0), 2) AS salario_base,
                ROUND(COALESCE(salarioencargos, 0), 2) AS salario_encargos,
                ROUND(COALESCE(totalhorasrs, 0), 2) AS custo_mo,
                ROUND(COALESCE(gastostotais, 0), 2) AS gastos_totais,
                ROUND(COALESCE(lucroobra, 0), 2) AS lucro_caixa,
                ROUND(COALESCE(porcmedido, 0), 1) AS porc_medido,
                ROUND(COALESCE(porcfaturado, 0), 1) AS porc_faturado,
                ROUND(COALESCE(porcpago, 0), 1) AS porc_pago
            FROM obra_fechamentos
            WHERE codigo = :id
            LIMIT 1
        ");
        $st->execute([':id' => $codObra]);
        $o = $st->fetch();
        if (!$o) {
            return null;
        }

        // Empreiteiros vinculados às propostas desta obra
        $stEmp = $this->pdo->prepare("
            SELECT ROUND(COALESCE(SUM(COALESCE(e.valortotalgeral, 0)), 0), 2)
            FROM obra_empreiteiros e
            INNER JOIN obra_fechamento_propostas fp ON fp.codprop = e.codprop
            WHERE fp.codfechaobra = :id
        ");
        $stEmp->execute([':id' => $codObra]);
        $totEmp = (float)($stEmp->fetchColumn() ?: 0);

        $stProps = $this->pdo->prepare("
            SELECT
                fp.codprop,
                COALESCE(NULLIF(fp.nproposta, ''), p.propn, '') AS nproposta,
                COALESCE(p.razaosocial, '') AS cliente,
                COALESCE(p.vendedor, '') AS vendedor,
                ROUND(COALESCE(p.valorbruto, 0), 2) AS valor_bruto
            FROM obra_fechamento_propostas fp
            LEFT JOIN com_pedidos p ON p.codigo = fp.codprop
            WHERE fp.codfechaobra = :id
            ORDER BY fp.codigo
        ");
        $stProps->execute([':id' => $codObra]);
        $propostas = $stProps->fetchAll();

        $prev = (float)$o['valor_previsto'];
        $fat = (float)$o['total_faturado'];
        $rec = (float)$o['total_recebido'];
        $saldoRec = max(0.0, round($fat - $rec, 2));
        $mp = (float)$o['custo_mp'];
        $sb = (float)$o['salario_base'];
        $enc = (float)$o['salario_encargos'];
        $gast = (float)$o['gastos_totais'];
        $lucCaixa = (float)$o['lucro_caixa'];
        $lucComp = round($fat - $gast, 2);

        $basePct = $fat > 0 ? $fat : ($prev > 0 ? $prev : 1.0);
        $pct = static fn(float $v): string => number_format(($v / $basePct) * 100, 1, ',', '.') . '%';

        $dre = [
            ['categoria' => 'ORÇAMENTO', 'descricao' => 'Valor Total Previsto (Propostas/Contrato)', 'valor' => $prev, 'pct' => '100,0%'],
            ['categoria' => 'RECEITA', 'descricao' => 'Total Faturado Líquido', 'valor' => $fat, 'pct' => number_format((float)$o['porc_faturado'], 1, ',', '.') . '% do prev.'],
            ['categoria' => 'RECEITA', 'descricao' => 'Total Efetivamente Recebido (Caixa)', 'valor' => $rec, 'pct' => number_format((float)$o['porc_pago'], 1, ',', '.') . '% do prev.'],
            ['categoria' => 'RECEITA', 'descricao' => 'Saldo a Receber (Faturado − Recebido)', 'valor' => $saldoRec, 'pct' => $pct($saldoRec)],
            ['categoria' => 'CUSTO DIRETO', 'descricao' => '(-) Matéria-Prima / Revestimentos', 'valor' => -$mp, 'pct' => $pct($mp)],
            ['categoria' => 'CUSTO DIRETO', 'descricao' => '(-) Mão de Obra Própria — Salário Base', 'valor' => -$sb, 'pct' => $pct($sb)],
            ['categoria' => 'CUSTO DIRETO', 'descricao' => '(-) Mão de Obra Própria — Encargos', 'valor' => -$enc, 'pct' => $pct($enc)],
            ['categoria' => 'CUSTO DIRETO', 'descricao' => '(-) Mão de Obra Terceirizada / Empreiteiros', 'valor' => -$totEmp, 'pct' => $pct($totEmp)],
            ['categoria' => 'TOTAL CUSTOS', 'descricao' => '(=) GASTOS TOTAIS CONSOLIDADOS', 'valor' => -$gast, 'pct' => $pct($gast)],
            ['categoria' => 'RESULTADO CAIXA', 'descricao' => '(=) LUCRO / PREJUÍZO REALIZADO (Caixa)', 'valor' => $lucCaixa, 'pct' => 'Margem: ' . ($rec > 0 ? number_format(($lucCaixa / $rec) * 100, 1, ',', '.') : '0,0') . '%'],
            ['categoria' => 'RESULTADO COMP.', 'descricao' => '(=) LUCRO / PREJUÍZO PROJETADO (Competência)', 'valor' => $lucComp, 'pct' => 'Margem: ' . ($fat > 0 ? number_format(($lucComp / $fat) * 100, 1, ',', '.') : '0,0') . '%'],
        ];

        return [
            'cabecalho' => $o,
            'dre' => $dre,
            'propostas' => $propostas,
        ];
    }

    // =========================================================================
    // 5. COMERCIAL, INDÚSTRIA/ESTOQUE & RH/FOLHA (VISÃO OPERACIONAL EXECUTIVA)
    // =========================================================================
    public function getOperacional(string $dataIni, string $dataFim, bool $incluirArquivo): array
    {
        $arq = self::arqClause($incluirArquivo);

        // 5.1 Comercial: Propostas & Pedidos
        $stProp = $this->pdo->prepare("
            SELECT
                COUNT(*) AS total_propostas,
                SUM(CASE WHEN UPPER(COALESCE(fechado, '')) = 'AC' THEN 1 ELSE 0 END) AS aprovadas_nf,
                SUM(CASE WHEN UPPER(COALESCE(fechado, '')) = 'AS' THEN 1 ELSE 0 END) AS aprovadas_sem_nf,
                SUM(CASE WHEN fechado IS NULL OR TRIM(fechado) = '' OR UPPER(TRIM(fechado)) = 'NA' THEN 1 ELSE 0 END) AS em_aberto,
                ROUND(COALESCE(SUM(COALESCE(NULLIF(valorliquido, 0), valorbruto, 0)), 0), 2) AS valor_emitido,
                ROUND(COALESCE(SUM(CASE WHEN UPPER(COALESCE(fechado, '')) IN ('AC', 'AS') THEN COALESCE(NULLIF(valorliquido, 0), valorbruto, 0) ELSE 0 END), 0), 2) AS valor_aprovado
            FROM com_propostas
            WHERE COALESCE(consfinal, 0) = 0
              AND data >= :ini AND data <= :fim
            {$arq}
        ");
        $stProp->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $propResumo = $stProp->fetch() ?: [];

        $stCons = $this->pdo->prepare("
            SELECT
                COUNT(*) AS qtd_cons_final,
                ROUND(COALESCE(SUM(COALESCE(NULLIF(valorliquido, 0), valorbruto, 0)), 0), 2) AS valor_cons_final
            FROM com_pedidos
            WHERE COALESCE(consfinal, 0) = 1
              AND COALESCE(datasaidaped, data) >= :ini AND COALESCE(datasaidaped, data) <= :fim
            {$arq}
        ");
        $stCons->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $consResumo = $stCons->fetch() ?: [];

        // Ranking de Vendedores (Pedidos/OS no período)
        $stVend = $this->pdo->prepare("
            SELECT
                COALESCE(NULLIF(TRIM(vendedor), ''), 'Não informado') AS vendedor,
                COUNT(*) AS qtd_pedidos,
                SUM(CASE WHEN COALESCE(consfinal, 0) = 1 THEN 1 ELSE 0 END) AS qtd_varejo,
                ROUND(COALESCE(SUM(COALESCE(NULLIF(valorliquido, 0), valorbruto, 0)), 0), 2) AS valor_total,
                ROUND(AVG(COALESCE(NULLIF(valorliquido, 0), valorbruto, 0)), 2) AS ticket_medio
            FROM com_pedidos
            WHERE data >= :ini AND data <= :fim
            {$arq}
            GROUP BY COALESCE(NULLIF(TRIM(vendedor), ''), 'Não informado')
            ORDER BY valor_total DESC
            LIMIT 15
        ");
        $stVend->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $rankingVendedores = $stVend->fetchAll();

        // Últimos fechamentos de Comissões
        $comissoes = $this->pdo->query("
            SELECT
                m.codmes,
                COALESCE(NULLIF(TRIM(CONCAT(COALESCE(v.nomevendedor, ''), ' ', COALESCE(v.sobrenome, ''))), ''), CONCAT('Vendedor #', COALESCE(m.codvend, 0))) AS vendedor,
                ROUND(COALESCE((SELECT SUM(COALESCE(i.totalcomissao, 0)) FROM fin_comissao_itens i WHERE i.codmes = m.codmes), 0), 2) AS total_comissao,
                ROUND(COALESCE((SELECT SUM(COALESCE(d.valor, 0)) FROM fin_vendedor_despesas d WHERE d.codmes = m.codmes), 0), 2) AS total_despesas
            FROM fin_comissao_meses m
            LEFT JOIN cad_vendedores v ON v.codvendedor = m.codvend
            ORDER BY m.codigo DESC
            LIMIT 12
        ")->fetchAll();

        // 5.2 Indústria, Estoque & Compras
        $mpResumo = $this->pdo->query("
            SELECT
                COUNT(*) AS total_itens,
                SUM(CASE WHEN COALESCE(estoque, 0) < COALESCE(estoqueminimo, 0) AND COALESCE(estoqueminimo, 0) > 0 THEN 1 ELSE 0 END) AS itens_abaixo_minimo,
                ROUND(COALESCE(SUM(GREATEST(0, COALESCE(estoque, 0)) * COALESCE(NULLIF(valortotalproduto, 0), preco, 0)), 0), 2) AS valor_estoque_mp
            FROM prod_materias_primas
            WHERE COALESCE(origem_arquivo, 0) = 0
        ")->fetch() ?: [];

        $mpAlertas = $this->pdo->query("
            SELECT
                codmateriaprima,
                COALESCE(descricao, '') AS descricao,
                COALESCE(nomefornecedor, '') AS fornecedor,
                COALESCE(unidade, 'KG') AS unidade,
                ROUND(COALESCE(estoque, 0), 2) AS estoque,
                ROUND(COALESCE(estoqueminimo, 0), 2) AS estoqueminimo,
                ROUND(GREATEST(0, COALESCE(estoqueminimo, 0) - COALESCE(estoque, 0)), 2) AS deficit,
                ROUND(COALESCE(NULLIF(valortotalproduto, 0), preco, 0), 2) AS custo_unit
            FROM prod_materias_primas
            WHERE COALESCE(origem_arquivo, 0) = 0
              AND COALESCE(estoqueminimo, 0) > 0
              AND COALESCE(estoque, 0) < COALESCE(estoqueminimo, 0)
            ORDER BY (COALESCE(estoqueminimo, 0) - COALESCE(estoque, 0)) DESC
            LIMIT 25
        ")->fetchAll();

        $stIndPer = $this->pdo->prepare("
            SELECT COUNT(*) AS qtd_ofs
            FROM prod_ordens_fabricacao
            WHERE data >= :ini AND data <= :fim
            {$arq}
        ");
        $stIndPer->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $qtdOfs = (int)($stIndPer->fetchColumn() ?: 0);

        $stTransf = $this->pdo->prepare("
            SELECT
                COUNT(*) AS qtd_transf,
                ROUND(COALESCE(SUM(COALESCE(qudematentregue, 0) - COALESCE(qudematdevol, 0)), 0), 2) AS kg_liquido
            FROM est_transferencias_obra
            WHERE data >= :ini AND data <= :fim
            {$arq}
        ");
        $stTransf->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $transfRow = $stTransf->fetch() ?: [];

        $prodProntoKg = (float)($this->pdo->query("
            SELECT ROUND(COALESCE(SUM(GREATEST(0, COALESCE(estoque, 0))), 0), 2) FROM est_produtos_prontos
        ")->fetchColumn() ?: 0);

        $stCompras = $this->pdo->prepare("
            SELECT
                codigo,
                COALESCE(pedidon, CAST(codigo AS CHAR)) AS pedidon,
                COALESCE(nomefornecedor, '') AS fornecedor,
                COALESCE(nffornecedor, '') AS nffornecedor,
                COALESCE(datapedido, datasaida) AS data_compra,
                ROUND(COALESCE(NULLIF(valorliquido, 0), valorbruto, 0), 2) AS valor_liquido,
                UPPER(COALESCE(NULLIF(TRIM(nomefornf), ''), 'PENDENTE')) AS status_compra
            FROM fin_compras_fornecedor
            WHERE COALESCE(datapedido, datasaida) >= :ini AND COALESCE(datapedido, datasaida) <= :fim
            ORDER BY codigo DESC
            LIMIT 30
        ");
        $stCompras->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $comprasLista = $stCompras->fetchAll();

        // 5.3 RH, Controle de Horas & Folha de Pagamento
        $funcsAtivos = (int)($this->pdo->query("
            SELECT COUNT(*)
            FROM rh_funcionarios
            WHERE datademissao IS NULL
              AND UPPER(COALESCE(ativo, 'ATIVO')) NOT LIKE '%INAT%'
              AND UPPER(COALESCE(ativo, 'ATIVO')) NOT LIKE '%DEMIT%'
        ")->fetchColumn() ?: 0);

        $stPonto = $this->pdo->prepare("
            SELECT
                ROUND(COALESCE(SUM(CASE WHEN UPPER(TRIM(COALESCE(codforne,''))) <> 'FALTA' AND TRIM(COALESCE(he,'')) = '' THEN TIME_TO_SEC(COALESCE(horastotal1,'00:00:00')) ELSE 0 END), 0) / 3600.0, 1) AS horas_normais,
                ROUND(COALESCE(SUM(CASE WHEN UPPER(TRIM(COALESCE(he,''))) = 'S' THEN TIME_TO_SEC(COALESCE(horastotal1,'00:00:00')) ELSE 0 END), 0) / 3600.0, 1) AS horas_extras,
                ROUND(COALESCE(SUM(CASE WHEN UPPER(TRIM(COALESCE(codforne,''))) = 'FALTA' THEN TIME_TO_SEC(COALESCE(horastotal1,'00:00:00')) ELSE 0 END), 0) / 3600.0, 1) AS horas_faltas,
                SUM(CASE WHEN UPPER(TRIM(COALESCE(comfirmado,''))) <> 'CONFIRMADO' THEN 1 ELSE 0 END) AS nao_confirmados
            FROM rh_controle_horas
            WHERE dia >= :ini AND dia <= :fim
            {$arq}
        ");
        $stPonto->execute([':ini' => $dataIni, ':fim' => $dataFim]);
        $pontoRow = $stPonto->fetch() ?: [];

        // Evolução da Folha de Pagamento (últimas 12 competências registradas)
        $folhaSerie = array_reverse($this->pdo->query("
            SELECT
                ano,
                mes,
                CONCAT(ano, '-', LPAD(mes, 2, '0')) AS ym,
                COUNT(*) AS qtd_funcionarios,
                ROUND(COALESCE(SUM(COALESCE(total_bruto, 0)), 0), 2) AS total_bruto,
                ROUND(COALESCE(SUM(COALESCE(tot_desconto, 0)), 0), 2) AS total_descontos,
                ROUND(COALESCE(SUM(COALESCE(NULLIF(salario_liquido, 0), totalareceber, 0)), 0), 2) AS total_liquido,
                ROUND(COALESCE(SUM(COALESCE(adiant_sal, 0)), 0), 2) AS total_adiantamento,
                ROUND(COALESCE(SUM(COALESCE(total_bruto, 0)) * 0.08, 2), 2) AS fgts_estimado
            FROM rh_folha_pagamento
            WHERE ano IS NOT NULL AND mes IS NOT NULL AND ano >= 2000 AND mes BETWEEN 1 AND 12
            GROUP BY ano, mes
            ORDER BY ano DESC, mes DESC
            LIMIT 12
        ")->fetchAll());

        $ultimaFolha = count($folhaSerie) > 0 ? $folhaSerie[count($folhaSerie) - 1] : null;

        $totProp = (int)($propResumo['total_propostas'] ?? 0);
        $aprovTotal = (int)($propResumo['aprovadas_nf'] ?? 0) + (int)($propResumo['aprovadas_sem_nf'] ?? 0);

        return [
            'comercial' => [
                'total_propostas' => $totProp,
                'aprovadas_nf' => (int)($propResumo['aprovadas_nf'] ?? 0),
                'aprovadas_sem_nf' => (int)($propResumo['aprovadas_sem_nf'] ?? 0),
                'aprovadas_total' => $aprovTotal,
                'em_aberto' => (int)($propResumo['em_aberto'] ?? 0),
                'taxa_conversao_pct' => $totProp > 0 ? round(($aprovTotal / $totProp) * 100, 1) : 0.0,
                'valor_emitido' => (float)($propResumo['valor_emitido'] ?? 0),
                'valor_aprovado' => (float)($propResumo['valor_aprovado'] ?? 0),
                'cons_final_qtd' => (int)($consResumo['qtd_cons_final'] ?? 0),
                'cons_final_valor' => (float)($consResumo['valor_cons_final'] ?? 0),
                'ranking_vendedores' => $rankingVendedores,
                'comissoes' => $comissoes,
            ],
            'industria' => [
                'total_mp' => (int)($mpResumo['total_itens'] ?? 0),
                'mp_abaixo_minimo' => (int)($mpResumo['itens_abaixo_minimo'] ?? 0),
                'valor_estoque_mp' => (float)($mpResumo['valor_estoque_mp'] ?? 0),
                'estoque_prod_pronto_kg' => $prodProntoKg,
                'qtd_ofs_periodo' => $qtdOfs,
                'qtd_transf_periodo' => (int)($transfRow['qtd_transf'] ?? 0),
                'kg_transferido_periodo' => (float)($transfRow['kg_liquido'] ?? 0),
                'alertas_mp' => $mpAlertas,
                'compras_recentes' => $comprasLista,
            ],
            'rh' => [
                'funcionarios_ativos' => $funcsAtivos,
                'horas_normais' => (float)($pontoRow['horas_normais'] ?? 0),
                'horas_extras' => (float)($pontoRow['horas_extras'] ?? 0),
                'horas_faltas' => (float)($pontoRow['horas_faltas'] ?? 0),
                'ponto_nao_confirmados' => (int)($pontoRow['nao_confirmados'] ?? 0),
                'ultima_folha' => $ultimaFolha,
                'folha_12m' => $folhaSerie,
            ],
        ];
    }

    // =========================================================================
    // 6. AUDITORIA & CONTROLE DE ACESSOS (sys_usuarios, sys_niveis, sys_audit_log)
    // =========================================================================
    public function getAuditoria(string $busca = '', string $modulo = ''): array
    {
        $usersRaw = $this->pdo->query("
            SELECT
                u.codacesso,
                u.usuario,
                u.senha,
                u.nivel,
                u.codnivel,
                COALESCE(NULLIF(TRIM(n.descricao), ''), u.nivel, 'Sem perfil') AS perfil,
                n.cadastro, n.proposta, n.creceber, n.cpagar, n.utilitario,
                n.produtividade, n.estoque, n.consumo, n.formulacao, n.financeiro, n.folha
            FROM sys_usuarios u
            LEFT JOIN sys_niveis n ON n.codnivel = u.codnivel
            ORDER BY u.usuario
        ")->fetchAll();

        $usuarios = [];
        foreach ($usersRaw as $u) {
            $isMaster = Auth::detectMaster((string)$u['perfil']) || Auth::detectMaster((string)$u['nivel']);
            $modulos = [];
            if ($isMaster) {
                $modulos[] = 'ACESSO TOTAL (MASTER)';
            } else {
                $mapMods = [
                    'financeiro' => 'Financeiro',
                    'creceber' => 'C. Receber',
                    'cpagar' => 'C. Pagar',
                    'proposta' => 'Comercial',
                    'consumo' => 'Obras',
                    'produtividade' => 'Fechamento',
                    'estoque' => 'Estoque',
                    'formulacao' => 'Formulação',
                    'folha' => 'RH/Folha',
                    'cadastro' => 'Cadastros',
                    'utilitario' => 'Utilitários',
                ];
                foreach ($mapMods as $col => $lbl) {
                    if ((int)($u[$col] ?? 0) === 1) {
                        $modulos[] = $lbl;
                    }
                }
            }

            $usuarios[] = [
                'codacesso' => (int)$u['codacesso'],
                'usuario' => (string)$u['usuario'],
                'perfil' => (string)$u['perfil'],
                'is_master' => $isMaster,
                'senha_segura' => PasswordHasher::isHashed((string)($u['senha'] ?? '')),
                'modulos' => $modulos,
            ];
        }

        $modulosDisp = $this->pdo->query("
            SELECT DISTINCT modulo
            FROM sys_audit_log
            WHERE modulo IS NOT NULL AND TRIM(modulo) <> ''
            ORDER BY modulo
        ")->fetchAll(PDO::FETCH_COLUMN);

        $where = ['1=1'];
        $params = [];
        $m = trim($modulo);
        if ($m !== '') {
            $where[] = 'modulo = :mod';
            $params[':mod'] = $m;
        }
        $b = trim($busca);
        if ($b !== '') {
            $where[] = '(usuario LIKE :b1 OR modulo LIKE :b2 OR acao LIKE :b3 OR detalhes LIKE :b4)';
            $like = "%{$b}%";
            $params[':b1'] = $like;
            $params[':b2'] = $like;
            $params[':b3'] = $like;
            $params[':b4'] = $like;
        }

        $stLogs = $this->pdo->prepare("
            SELECT id, data_hora, COALESCE(usuario, '') AS usuario,
                   COALESCE(modulo, '') AS modulo, COALESCE(acao, '') AS acao,
                   COALESCE(detalhes, '') AS detalhes
            FROM sys_audit_log
            WHERE " . implode(' AND ', $where) . "
            ORDER BY id DESC
            LIMIT 200
        ");
        $stLogs->execute($params);

        return [
            'usuarios' => $usuarios,
            'modulos_disponiveis' => $modulosDisp,
            'logs' => $stLogs->fetchAll(),
        ];
    }
}
