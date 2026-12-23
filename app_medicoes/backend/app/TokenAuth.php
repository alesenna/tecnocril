<?php
/**
 * Autenticação via Token Bearer (HMAC-SHA256) integrada ao `sys_usuarios` + `sys_niveis` da Tecnocril.
 *
 * Regra de permissão para o App Android de Medições:
 *   O usuário precisa ser Master/Total OU ter acesso ao módulo Comercial/Propostas (`proposta = 1`)
 *   OU ao módulo Consumo/Medições (`consumo = 1`).
 */

declare(strict_types=1);

final class TokenAuth
{
    private PDO $pdo;
    private array $appConfig;

    public function __construct(PDO $pdo, array $appConfig)
    {
        $this->pdo = $pdo;
        $this->appConfig = $appConfig;
    }

    public static function detectMaster(?string $perfil): bool
    {
        $p = function_exists('mb_strtoupper')
            ? mb_strtoupper(trim((string)$perfil), 'UTF-8')
            : strtoupper(trim((string)$perfil));
        return strpos($p, 'NÍVEL 0') !== false
            || strpos($p, 'NIVEL 0') !== false
            || strpos($p, 'TOTAL') !== false
            || strpos($p, 'MASTER') !== false;
    }

    public static function canAccessMedicoesApp(array $perms, bool $isMaster): bool
    {
        return $isMaster || !empty($perms['proposta']) || !empty($perms['consumo']);
    }

    public function login(string $login, string $password): array
    {
        $login = trim($login);
        if ($login === '' || $password === '') {
            return ['ok' => false, 'code' => 'VALIDATION', 'message' => 'Informe usuário e senha.'];
        }

        $stmt = $this->pdo->prepare("
            SELECT
                u.codacesso, u.usuario, u.senha, u.nivel, u.codnivel,
                n.descricao AS perfil_descricao,
                n.cadastro, n.proposta, n.creceber, n.cpagar, n.utilitario,
                n.produtividade, n.estoque, n.consumo, n.formulacao, n.financeiro, n.folha
            FROM sys_usuarios u
            LEFT JOIN sys_niveis n ON n.codnivel = u.codnivel
            WHERE UPPER(TRIM(u.usuario)) = UPPER(TRIM(:login))
            LIMIT 1
        ");
        $stmt->execute([':login' => $login]);
        $row = $stmt->fetch();

        if (!$row) {
            return ['ok' => false, 'code' => 'INVALID', 'message' => 'Usuário ou senha inválidos.'];
        }

        $storedPassword = (string)($row['senha'] ?? '');
        $codAcesso = (int)$row['codacesso'];
        $usuarioLogin = trim((string)$row['usuario']);

        if (trim($storedPassword) === '') {
            return [
                'ok' => false,
                'code' => 'NO_PASSWORD',
                'message' => 'Este usuário ainda não tem senha cadastrada. Defina a senha primeiro no sistema Tecnocril ERP.',
            ];
        }

        $needsRehash = false;
        if (!PasswordHasher::verify($password, $storedPassword, $needsRehash)) {
            $this->logAction($usuarioLogin, 'App Medições', 'LOGIN_APP_FALHA', 'Senha incorreta no App Android de Medições');
            return ['ok' => false, 'code' => 'INVALID', 'message' => 'Usuário ou senha inválidos.'];
        }

        if ($needsRehash) {
            try {
                $upd = $this->pdo->prepare("UPDATE sys_usuarios SET senha = :h WHERE codacesso = :id");
                $upd->execute([':h' => PasswordHasher::hash($password), ':id' => $codAcesso]);
            } catch (Throwable $e) {
                // Não bloqueia login caso a atualização falhe
            }
        }

        $perfilDesc = trim((string)($row['perfil_descricao'] ?? ''));
        if ($perfilDesc === '') {
            $perfilDesc = trim((string)($row['nivel'] ?? 'Usuário'));
        }
        $isMaster = self::detectMaster($perfilDesc) || self::detectMaster((string)($row['nivel'] ?? ''));

        $perms = [
            'proposta'      => $isMaster || (int)($row['proposta'] ?? 0) === 1,
            'consumo'       => $isMaster || (int)($row['consumo'] ?? 0) === 1,
            'produtividade' => $isMaster || (int)($row['produtividade'] ?? 0) === 1,
        ];

        if (!self::canAccessMedicoesApp($perms, $isMaster)) {
            $this->logAction($usuarioLogin, 'App Medições', 'LOGIN_APP_NEGADO', "Perfil '{$perfilDesc}' sem acesso a Propostas ou Medições");
            return [
                'ok' => false,
                'code' => 'FORBIDDEN',
                'message' => 'Acesso negado. Seu perfil precisa ter permissão em "Comercial / Propostas" ou "Consumo / Medições".',
            ];
        }

        $user = [
            'id' => $codAcesso,
            'login' => $usuarioLogin,
            'codnivel' => $row['codnivel'] !== null ? (int)$row['codnivel'] : null,
            'perfil' => $perfilDesc,
            'is_master' => $isMaster,
            'permissoes' => $perms,
        ];

        $token = $this->issueToken($user);
        $this->logAction($usuarioLogin, 'App Medições', 'LOGIN_APP', "Acesso mobile autorizado | Perfil: {$perfilDesc}");

        return [
            'ok' => true,
            'code' => 'OK',
            'token' => $token,
            'user' => $user,
        ];
    }

    public function requireUser(): array
    {
        $token = api_get_bearer_token();
        if ($token === null || $token === '') {
            api_json(['ok' => false, 'code' => 'UNAUTHORIZED', 'message' => 'Sessão expirada. Faça login novamente.'], 401);
        }
        $payload = $this->verifyToken($token);
        if ($payload === null) {
            api_json(['ok' => false, 'code' => 'UNAUTHORIZED', 'message' => 'Token inválido ou expirado. Faça login novamente.'], 401);
        }

        // Revalida permissão no banco em tempo real (se o admin revogar no ERP, bloqueia na hora)
        $stmt = $this->pdo->prepare("
            SELECT u.codacesso, u.usuario, u.nivel, u.codnivel,
                   n.descricao AS perfil_descricao, n.proposta, n.consumo, n.produtividade
            FROM sys_usuarios u
            LEFT JOIN sys_niveis n ON n.codnivel = u.codnivel
            WHERE u.codacesso = :id
            LIMIT 1
        ");
        $stmt->execute([':id' => (int)($payload['uid'] ?? 0)]);
        $row = $stmt->fetch();
        if (!$row) {
            api_json(['ok' => false, 'code' => 'UNAUTHORIZED', 'message' => 'Usuário não encontrado.'], 401);
        }

        $perfilDesc = trim((string)($row['perfil_descricao'] ?? '')) ?: trim((string)($row['nivel'] ?? 'Usuário'));
        $isMaster = self::detectMaster($perfilDesc) || self::detectMaster((string)($row['nivel'] ?? ''));
        $perms = [
            'proposta'      => $isMaster || (int)($row['proposta'] ?? 0) === 1,
            'consumo'       => $isMaster || (int)($row['consumo'] ?? 0) === 1,
            'produtividade' => $isMaster || (int)($row['produtividade'] ?? 0) === 1,
        ];
        if (!self::canAccessMedicoesApp($perms, $isMaster)) {
            api_json(['ok' => false, 'code' => 'FORBIDDEN', 'message' => 'Permissão revogada para o App de Medições.'], 403);
        }

        return [
            'id' => (int)$row['codacesso'],
            'login' => trim((string)$row['usuario']),
            'codnivel' => $row['codnivel'] !== null ? (int)$row['codnivel'] : null,
            'perfil' => $perfilDesc,
            'is_master' => $isMaster,
            'permissoes' => $perms,
        ];
    }

    public function logAction(string $usuario, string $modulo, string $acao, ?string $detalhes = null): void
    {
        try {
            $ip = $_SERVER['REMOTE_ADDR'] ?? '';
            $det = trim(($detalhes ?? '') . ($ip !== '' ? " | IP: {$ip}" : ''));
            $stmt = $this->pdo->prepare("
                INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes)
                VALUES (:u, :m, :a, :d)
            ");
            $stmt->execute([':u' => $usuario, ':m' => $modulo, ':a' => $acao, ':d' => $det !== '' ? $det : null]);
        } catch (Throwable $e) {
            // Não interrompe o fluxo em caso de erro de auditoria
        }
    }

    private function issueToken(array $user): string
    {
        $ttl = (int)($this->appConfig['token_ttl'] ?? 604800);
        $now = time();
        $header = self::b64u(json_encode(['alg' => 'HS256', 'typ' => 'JWT']));
        $payload = self::b64u(json_encode([
            'uid' => $user['id'],
            'sub' => $user['login'],
            'iat' => $now,
            'exp' => $now + $ttl,
        ]));
        $sig = self::b64u(hash_hmac('sha256', "{$header}.{$payload}", $this->secret(), true));
        return "{$header}.{$payload}.{$sig}";
    }

    private function verifyToken(string $token): ?array
    {
        $parts = explode('.', $token);
        if (count($parts) !== 3) {
            return null;
        }
        [$h, $p, $s] = $parts;
        $expected = self::b64u(hash_hmac('sha256', "{$h}.{$p}", $this->secret(), true));
        if (!hash_equals($expected, $s)) {
            return null;
        }
        $data = json_decode(self::b64uDecode($p), true);
        if (!is_array($data) || empty($data['uid']) || (int)($data['exp'] ?? 0) < time()) {
            return null;
        }
        return $data;
    }

    private function secret(): string
    {
        return (string)($this->appConfig['token_secret'] ?? 'TECNOCRIL_MEDICOES_SECRET_FALLBACK');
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
