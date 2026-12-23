<?php
/**
 * Autenticação e Gestão de Obras/Medições do Cliente Final (Google Play Store).
 *
 * Isolado de `sys_usuarios` (equipe interna): o cliente final só enxerga e edita
 * as PRÓPRIAS obras e medições, sem acesso a custos internos, formulações ou dados de terceiros.
 */

declare(strict_types=1);

final class ClienteAppService
{
    private PDO $pdo;
    private array $appConfig;

    public function __construct(PDO $pdo, array $appConfig)
    {
        $this->pdo = $pdo;
        $this->appConfig = $appConfig;
    }

    public function garantirTabelas(): void
    {
        $this->pdo->exec("
            CREATE TABLE IF NOT EXISTS app_clientes_externos (
                codigo INT NOT NULL AUTO_INCREMENT,
                nome VARCHAR(150) NOT NULL,
                email VARCHAR(150) NOT NULL,
                telefone VARCHAR(30) NULL,
                cpf_cnpj VARCHAR(25) NULL,
                cidade VARCHAR(100) NULL,
                uf VARCHAR(2) NULL,
                senha_hash VARCHAR(255) NOT NULL,
                cod_cliente_erp INT NULL,
                ativo TINYINT(1) NOT NULL DEFAULT 1,
                criado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (codigo),
                UNIQUE KEY uq_app_cli_email (email)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
        ");

        $this->pdo->exec("
            CREATE TABLE IF NOT EXISTS app_cliente_obras (
                codigo INT NOT NULL AUTO_INCREMENT,
                cod_cliente_app INT NOT NULL,
                titulo_obra VARCHAR(150) NOT NULL,
                tipo_imovel VARCHAR(40) NOT NULL DEFAULT 'Residencial',
                cep VARCHAR(15) NULL,
                endereco VARCHAR(220) NULL,
                cidade VARCHAR(100) NULL,
                uf VARCHAR(2) NULL,
                obs TEXT NULL,
                status VARCHAR(25) NOT NULL DEFAULT 'RASCUNHO',
                total_m2 DECIMAL(15,4) NOT NULL DEFAULT 0,
                cod_proposta_gerada INT NULL,
                propn_gerada VARCHAR(30) NULL,
                valor_orcado_venda DECIMAL(15,2) NOT NULL DEFAULT 0,
                custo_estimado_mp DECIMAL(15,2) NOT NULL DEFAULT 0,
                enviada_em DATETIME NULL,
                atualizado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                PRIMARY KEY (codigo),
                KEY idx_app_cli_obra_cli (cod_cliente_app),
                KEY idx_app_cli_obra_status (status)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
        ");

        $this->pdo->exec("
            CREATE TABLE IF NOT EXISTS app_cliente_obra_itens (
                codigo INT NOT NULL AUTO_INCREMENT,
                cod_obra_app INT NOT NULL,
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
                KEY idx_app_cli_it_obra (cod_obra_app)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
        ");
    }

    // ==================== CADASTRO E LOGIN DO CLIENTE FINAL ====================
    public function registrarCliente(array $body): array
    {
        $this->garantirTabelas();

        $nome = trim((string)($body['nome'] ?? ''));
        $email = strtolower(trim((string)($body['email'] ?? '')));
        $telefone = trim((string)($body['telefone'] ?? ''));
        $cpfCnpj = trim((string)($body['cpf_cnpj'] ?? ''));
        $cidade = trim((string)($body['cidade'] ?? ''));
        $uf = strtoupper(substr(trim((string)($body['uf'] ?? '')), 0, 2));
        $senha = (string)($body['senha'] ?? '');

        if ($nome === '' || strlen($nome) < 3) {
            throw new InvalidArgumentException('Informe seu nome completo ou razão social.');
        }
        if (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
            throw new InvalidArgumentException('Informe um e-mail válido.');
        }
        if (strlen($senha) < 6) {
            throw new InvalidArgumentException('A senha deve ter pelo menos 6 caracteres.');
        }

        $stCheck = $this->pdo->prepare("SELECT codigo FROM app_clientes_externos WHERE LOWER(email) = :e LIMIT 1");
        $stCheck->execute([':e' => $email]);
        if ($stCheck->fetch()) {
            throw new InvalidArgumentException('Este e-mail já está cadastrado. Faça login para acessar suas obras.');
        }

        $hash = PasswordHasher::hash($senha);
        $ins = $this->pdo->prepare("
            INSERT INTO app_clientes_externos (nome, email, telefone, cpf_cnpj, cidade, uf, senha_hash, ativo)
            VALUES (:n, :e, :t, :doc, :cid, :uf, :h, 1)
        ");
        $ins->execute([
            ':n' => $nome, ':e' => $email, ':t' => $telefone,
            ':doc' => $cpfCnpj, ':cid' => $cidade, ':uf' => $uf, ':h' => $hash,
        ]);
        $id = (int)$this->pdo->lastInsertId();

        $cliente = [
            'id' => $id,
            'tipo_conta' => 'cliente',
            'nome' => $nome,
            'email' => $email,
            'telefone' => $telefone,
            'cpf_cnpj' => $cpfCnpj,
            'cidade' => $cidade,
            'uf' => $uf,
        ];

        $this->logAudit($email, 'APP_CLIENTE_CADASTRO', "Novo cliente Play Store cadastrado: {$nome}");
        return ['ok' => true, 'token' => $this->issueClientToken($cliente), 'user' => $cliente];
    }

    public function loginCliente(string $email, string $senha): array
    {
        $this->garantirTabelas();
        $email = strtolower(trim($email));
        if ($email === '' || $senha === '') {
            return ['ok' => false, 'code' => 'VALIDATION', 'message' => 'Informe seu e-mail e senha.'];
        }

        $stmt = $this->pdo->prepare("
            SELECT codigo, nome, email, telefone, cpf_cnpj, cidade, uf, senha_hash, ativo
            FROM app_clientes_externos
            WHERE LOWER(email) = :e
            LIMIT 1
        ");
        $stmt->execute([':e' => $email]);
        $row = $stmt->fetch();
        if (!$row || (int)$row['ativo'] !== 1) {
            return ['ok' => false, 'code' => 'INVALID', 'message' => 'E-mail ou senha inválidos.'];
        }

        $needs = false;
        if (!PasswordHasher::verify($senha, (string)$row['senha_hash'], $needs)) {
            return ['ok' => false, 'code' => 'INVALID', 'message' => 'E-mail ou senha inválidos.'];
        }

        $cliente = [
            'id' => (int)$row['codigo'],
            'tipo_conta' => 'cliente',
            'nome' => (string)$row['nome'],
            'email' => (string)$row['email'],
            'telefone' => (string)($row['telefone'] ?? ''),
            'cpf_cnpj' => (string)($row['cpf_cnpj'] ?? ''),
            'cidade' => (string)($row['cidade'] ?? ''),
            'uf' => (string)($row['uf'] ?? ''),
        ];

        return ['ok' => true, 'code' => 'OK', 'token' => $this->issueClientToken($cliente), 'user' => $cliente];
    }

    public function requireCliente(): array
    {
        $this->garantirTabelas();
        $token = api_get_bearer_token();
        if ($token === null || $token === '') {
            api_json(['ok' => false, 'code' => 'UNAUTHORIZED', 'message' => 'Sessão expirada. Entre novamente.'], 401);
        }
        $payload = $this->verifyClientToken($token);
        if ($payload === null) {
            api_json(['ok' => false, 'code' => 'UNAUTHORIZED', 'message' => 'Token inválido ou expirado.'], 401);
        }

        $stmt = $this->pdo->prepare("SELECT codigo, nome, email, telefone, cpf_cnpj, cidade, uf, ativo FROM app_clientes_externos WHERE codigo = :id LIMIT 1");
        $stmt->execute([':id' => (int)$payload['cid']]);
        $row = $stmt->fetch();
        if (!$row || (int)$row['ativo'] !== 1) {
            api_json(['ok' => false, 'code' => 'UNAUTHORIZED', 'message' => 'Conta de cliente inativa ou não encontrada.'], 401);
        }

        return [
            'id' => (int)$row['codigo'],
            'tipo_conta' => 'cliente',
            'nome' => (string)$row['nome'],
            'email' => (string)$row['email'],
            'telefone' => (string)($row['telefone'] ?? ''),
            'cpf_cnpj' => (string)($row['cpf_cnpj'] ?? ''),
            'cidade' => (string)($row['cidade'] ?? ''),
            'uf' => (string)($row['uf'] ?? ''),
        ];
    }

    // ==================== CATÁLOGO PÚBLICO DE PRODUTOS (SOMENTE COM FORMULAÇÃO, PREÇO, COR E FAIXA = N) ====================
    public function listarCatalogoProdutos(string $busca = ''): array
    {
        $q = trim($busca);
        $qLike = '%' . $q . '%';
        $stmt = $this->pdo->prepare("
            SELECT p.codigomat AS codprod,
                   COALESCE(p.material, '') AS material,
                   COALESCE(p.cor, '') AS cor,
                   COALESCE(p.cartela, '') AS cartela,
                   COALESCE(NULLIF(TRIM(p.faixa), ''), 'N') AS faixa
            FROM cad_produtos p
            WHERE UPPER(COALESCE(NULLIF(TRIM(p.ativo), ''), 'SIM')) NOT IN ('NAO', 'NÃO', 'N', '0')
              AND COALESCE(p.codformulacao, 0) > 0
              AND EXISTS (SELECT 1 FROM prod_formulacoes f WHERE f.codformulacao = p.codformulacao)
              AND COALESCE(p.preco, 0) > 0
              AND NULLIF(TRIM(COALESCE(p.cor, '')), '') IS NOT NULL
              AND UPPER(COALESCE(NULLIF(TRIM(p.faixa), ''), 'N')) = 'N'
              AND (:q = '' OR p.material LIKE :ql1 OR p.cor LIKE :ql2)
            ORDER BY p.material
            LIMIT 100
        ");
        $stmt->execute([':q' => $q, ':ql1' => $qLike, ':ql2' => $qLike]);
        return $stmt->fetchAll();
    }

    // ==================== OBRAS E MEDIÇÕES DO CLIENTE FINAL ====================
    public function listarObrasDoCliente(int $codClienteApp): array
    {
        $this->garantirTabelas();
        $stmt = $this->pdo->prepare("
            SELECT o.codigo, o.titulo_obra, o.tipo_imovel, COALESCE(o.cep,'') AS cep,
                   COALESCE(o.endereco,'') AS endereco, COALESCE(o.cidade,'') AS cidade, COALESCE(o.uf,'') AS uf,
                   COALESCE(o.obs,'') AS obs, o.status, COALESCE(o.total_m2, 0) AS total_m2,
                   o.cod_proposta_gerada, COALESCE(o.propn_gerada,'') AS propn_gerada,
                   COALESCE(o.valor_orcado_venda, 0) AS valor_orcado_venda,
                   o.enviada_em, o.atualizado_em,
                   (SELECT COUNT(*) FROM app_cliente_obra_itens i WHERE i.cod_obra_app = o.codigo) AS qtd_lancamentos
            FROM app_cliente_obras o
            WHERE o.cod_cliente_app = :cid
            ORDER BY o.atualizado_em DESC, o.codigo DESC
        ");
        $stmt->execute([':cid' => $codClienteApp]);
        return $stmt->fetchAll();
    }

    public function obterObraDoCliente(int $codClienteApp, int $codObra): array
    {
        $this->garantirTabelas();
        $stmt = $this->pdo->prepare("
            SELECT * FROM app_cliente_obras
            WHERE codigo = :id AND cod_cliente_app = :cid
            LIMIT 1
        ");
        $stmt->execute([':id' => $codObra, ':cid' => $codClienteApp]);
        $obra = $stmt->fetch();
        if (!$obra) {
            throw new RuntimeException('Obra não encontrada para sua conta.');
        }

        $stIt = $this->pdo->prepare("
            SELECT codigo, cod_obra_app, codproduto, nomeproduto, cor, faixa, local, comp, altura, x, totalm2, COALESCE(obs,'') AS obs
            FROM app_cliente_obra_itens
            WHERE cod_obra_app = :id
            ORDER BY codigo
        ");
        $stIt->execute([':id' => $codObra]);
        return ['obra' => $obra, 'detalhes' => $stIt->fetchAll()];
    }

    public function salvarObraDoCliente(int $codClienteApp, string $clienteEmail, array $body): array
    {
        $this->garantirTabelas();

        $codObra = (int)($body['codigo'] ?? 0);
        $titulo = trim((string)($body['titulo_obra'] ?? ''));
        if ($titulo === '') {
            throw new InvalidArgumentException('Informe o nome/título da sua obra.');
        }
        $tipoImovel = trim((string)($body['tipo_imovel'] ?? 'Residencial')) ?: 'Residencial';
        $cep = trim((string)($body['cep'] ?? ''));
        $endereco = trim((string)($body['endereco'] ?? ''));
        $cidade = trim((string)($body['cidade'] ?? ''));
        $uf = strtoupper(substr(trim((string)($body['uf'] ?? '')), 0, 2));
        $obs = trim((string)($body['obs'] ?? ''));
        $enviar = !empty($body['enviar_tecnocril']);
        $rawDets = is_array($body['detalhes'] ?? null) ? $body['detalhes'] : [];

        if ($codObra > 0) {
            $stOwn = $this->pdo->prepare("SELECT status FROM app_cliente_obras WHERE codigo = :id AND cod_cliente_app = :cid LIMIT 1");
            $stOwn->execute([':id' => $codObra, ':cid' => $codClienteApp]);
            $cur = $stOwn->fetch();
            if (!$cur) {
                throw new RuntimeException('Obra não encontrada para sua conta.');
            }
            if (strtoupper((string)$cur['status']) === 'PROPOSTA_GERADA') {
                throw new RuntimeException('Esta obra já gerou proposta oficial na Tecnocril e está bloqueada para edição.');
            }
        }

        // Busca faixa oficial em cad_produtos
        $prodMap = [];
        $prodIds = array_values(array_unique(array_filter(array_map(static fn($d) => (int)($d['codproduto'] ?? 0), $rawDets))));
        if (!empty($prodIds)) {
            $in = implode(',', array_fill(0, count($prodIds), '?'));
            $stP = $this->pdo->prepare("SELECT codigomat, material, COALESCE(NULLIF(TRIM(faixa),''),'N') AS faixa FROM cad_produtos WHERE codigomat IN ({$in})");
            $stP->execute($prodIds);
            foreach ($stP->fetchAll() as $p) {
                $prodMap[(int)$p['codigomat']] = $p;
            }
        }

        $dets = [];
        $totalM2 = 0.0;
        foreach ($rawDets as $d) {
            $cp = isset($d['codproduto']) && (int)$d['codproduto'] > 0 ? (int)$d['codproduto'] : null;
            $fx = $cp !== null && isset($prodMap[$cp]) ? (string)$prodMap[$cp]['faixa'] : (strtoupper(trim((string)($d['faixa'] ?? 'N'))) === 'S' ? 'S' : 'N');
            $nome = trim((string)($d['nomeproduto'] ?? ''));
            if ($nome === '' && $cp !== null && isset($prodMap[$cp])) {
                $nome = (string)$prodMap[$cp]['material'];
            }
            $comp = (float)($d['comp'] ?? 0);
            $alt = (float)($d['altura'] ?? 0);
            $x = (float)($d['x'] ?? 1);
            if ($x == 0.0) {
                $x = 1.0;
            }
            $tot = MedicaoService::calcularTotalM2($comp, $alt, $x, $fx);
            $totalM2 += $tot;
            $dets[] = [
                'codproduto' => $cp,
                'nomeproduto' => $nome,
                'cor' => trim((string)($d['cor'] ?? '')),
                'faixa' => $fx,
                'local' => trim((string)($d['local'] ?? '')),
                'comp' => round($comp, 4),
                'altura' => round($alt, 4),
                'x' => round($x, 4),
                'totalm2' => $tot,
                'obs' => trim((string)($d['obs'] ?? '')),
            ];
        }
        $totalM2 = round($totalM2, 4);

        if ($enviar && count($dets) === 0) {
            throw new InvalidArgumentException('Lance ao menos uma parede/área medida antes de enviar para orçamento da Tecnocril.');
        }

        $novoStatus = $enviar ? 'ENVIADA' : 'RASCUNHO';

        $this->pdo->beginTransaction();
        try {
            if ($codObra <= 0) {
                $ins = $this->pdo->prepare("
                    INSERT INTO app_cliente_obras
                      (cod_cliente_app, titulo_obra, tipo_imovel, cep, endereco, cidade, uf, obs, status, total_m2, enviada_em)
                    VALUES
                      (:cid, :tit, :tp, :cep, :end, :city, :uf, :obs, :st, :tot, :env)
                ");
                $ins->execute([
                    ':cid' => $codClienteApp, ':tit' => $titulo, ':tp' => $tipoImovel,
                    ':cep' => $cep, ':end' => $endereco, ':city' => $cidade, ':uf' => $uf,
                    ':obs' => $obs, ':st' => $novoStatus, ':tot' => $totalM2,
                    ':env' => $enviar ? date('Y-m-d H:i:s') : null,
                ]);
                $codObra = (int)$this->pdo->lastInsertId();
            } else {
                $upd = $this->pdo->prepare("
                    UPDATE app_cliente_obras
                    SET titulo_obra=:tit, tipo_imovel=:tp, cep=:cep, endereco=:end, cidade=:city, uf=:uf,
                        obs=:obs, total_m2=:tot,
                        status=CASE WHEN :env1=1 THEN 'ENVIADA' ELSE status END,
                        enviada_em=CASE WHEN :env2=1 THEN NOW() ELSE enviada_em END
                    WHERE codigo=:id AND cod_cliente_app=:cid
                ");
                $upd->execute([
                    ':tit' => $titulo, ':tp' => $tipoImovel, ':cep' => $cep, ':end' => $endereco,
                    ':city' => $cidade, ':uf' => $uf, ':obs' => $obs, ':tot' => $totalM2,
                    ':env1' => $enviar ? 1 : 0, ':env2' => $enviar ? 1 : 0,
                    ':id' => $codObra, ':cid' => $codClienteApp,
                ]);
            }

            $this->pdo->prepare("DELETE FROM app_cliente_obra_itens WHERE cod_obra_app = :id")->execute([':id' => $codObra]);
            $insIt = $this->pdo->prepare("
                INSERT INTO app_cliente_obra_itens
                  (cod_obra_app, codproduto, nomeproduto, cor, faixa, local, comp, altura, x, totalm2, obs)
                VALUES
                  (:o, :cp, :nome, :cor, :fx, :loc, :c, :a, :x, :t, :obs)
            ");
            foreach ($dets as $d) {
                $insIt->execute([
                    ':o' => $codObra, ':cp' => $d['codproduto'], ':nome' => $d['nomeproduto'], ':cor' => $d['cor'],
                    ':fx' => $d['faixa'], ':loc' => $d['local'], ':c' => $d['comp'], ':a' => $d['altura'],
                    ':x' => $d['x'], ':t' => $d['totalm2'], ':obs' => $d['obs'],
                ]);
            }

            $this->pdo->commit();
        } catch (Throwable $e) {
            if ($this->pdo->inTransaction()) {
                $this->pdo->rollBack();
            }
            throw $e;
        }

        if ($enviar) {
            $this->logAudit($clienteEmail, 'APP_CLIENTE_ENVIOU_MEDICAO', "Obra #{$codObra} '{$titulo}' enviada para orçamento Tecnocril ({$totalM2} m²)");
        }
        return $this->obterObraDoCliente($codClienteApp, $codObra);
    }

    public function excluirObraDoCliente(int $codClienteApp, int $codObra): void
    {
        $this->garantirTabelas();
        $st = $this->pdo->prepare("SELECT status FROM app_cliente_obras WHERE codigo = :id AND cod_cliente_app = :cid LIMIT 1");
        $st->execute([':id' => $codObra, ':cid' => $codClienteApp]);
        $row = $st->fetch();
        if (!$row) {
            throw new RuntimeException('Obra não encontrada.');
        }
        if (strtoupper((string)$row['status']) === 'PROPOSTA_GERADA') {
            throw new RuntimeException('Não é possível excluir uma obra que já virou proposta oficial.');
        }
        $this->pdo->beginTransaction();
        try {
            $this->pdo->prepare("DELETE FROM app_cliente_obra_itens WHERE cod_obra_app = :id")->execute([':id' => $codObra]);
            $this->pdo->prepare("DELETE FROM app_cliente_obras WHERE codigo = :id AND cod_cliente_app = :cid")->execute([':id' => $codObra, ':cid' => $codClienteApp]);
            $this->pdo->commit();
        } catch (Throwable $e) {
            if ($this->pdo->inTransaction()) {
                $this->pdo->rollBack();
            }
            throw $e;
        }
    }

    // ==================== VISÃO DA EQUIPE TECNOCRIL (SOLICITAÇÕES RECEBIDAS) ====================
    public function listarSolicitacoesParaEquipe(string $status = 'ENVIADA'): array
    {
        $this->garantirTabelas();
        $st = strtoupper(trim($status));
        $stmt = $this->pdo->prepare("
            SELECT o.codigo, o.titulo_obra, o.tipo_imovel, COALESCE(o.endereco,'') AS endereco,
                   COALESCE(o.cidade,'') AS cidade, COALESCE(o.uf,'') AS uf,
                   o.status, COALESCE(o.total_m2,0) AS total_m2, o.propn_gerada,
                   o.valor_orcado_venda, o.custo_estimado_mp, o.enviada_em, o.atualizado_em,
                   c.nome AS cliente_nome, c.email AS cliente_email, COALESCE(c.telefone,'') AS cliente_telefone
            FROM app_cliente_obras o
            INNER JOIN app_clientes_externos c ON c.codigo = o.cod_cliente_app
            WHERE (:st = 'TODAS' OR UPPER(o.status) = :st2)
            ORDER BY o.enviada_em DESC, o.atualizado_em DESC
            LIMIT 100
        ");
        $stmt->execute([':st' => $st, ':st2' => $st]);
        return $stmt->fetchAll();
    }

    // ==================== JWT EXCLUSIVO DO CLIENTE FINAL ====================
    private function issueClientToken(array $cliente): string
    {
        $ttl = (int)($this->appConfig['token_ttl'] ?? 604800);
        $now = time();
        $h = self::b64u(json_encode(['alg' => 'HS256', 'typ' => 'JWT']));
        $p = self::b64u(json_encode(['role' => 'cliente', 'cid' => $cliente['id'], 'sub' => $cliente['email'], 'iat' => $now, 'exp' => $now + $ttl]));
        $s = self::b64u(hash_hmac('sha256', "{$h}.{$p}", $this->secret(), true));
        return "{$h}.{$p}.{$s}";
    }

    private function verifyClientToken(string $token): ?array
    {
        $parts = explode('.', $token);
        if (count($parts) !== 3) {
            return null;
        }
        [$h, $p, $s] = $parts;
        $expSig = self::b64u(hash_hmac('sha256', "{$h}.{$p}", $this->secret(), true));
        if (!hash_equals($expSig, $s)) {
            return null;
        }
        $data = json_decode(self::b64uDecode($p), true);
        if (!is_array($data) || ($data['role'] ?? '') !== 'cliente' || empty($data['cid']) || (int)($data['exp'] ?? 0) < time()) {
            return null;
        }
        return $data;
    }

    private function secret(): string
    {
        return 'CLI_' . (string)($this->appConfig['token_secret'] ?? 'TECNOCRIL_MEDICOES_SECRET_FALLBACK');
    }

    private function logAudit(string $usuario, string $acao, string $detalhes): void
    {
        try {
            $stmt = $this->pdo->prepare("INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (:u, 'App Cliente', :a, :d)");
            $stmt->execute([':u' => $usuario, ':a' => $acao, ':d' => $detalhes]);
        } catch (Throwable $e) {
        }
    }

    private static function b64u(string $data): string
    {
        return rtrim(strtr(base64_encode($data), '+/', '-_'), '=');
    }

    private static function b64uDecode(string $data): string
    {
        $rem = strlen($data) % 4;
        if ($rem > 0) {
            $data .= str_repeat('=', 4 - $rem);
        }
        return (string)base64_decode(strtr($data, '-_', '+/'));
    }
}
