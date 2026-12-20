<?php
/**
 * Autenticação e Controle de Acesso (RBAC) compartilhados com o sistema Tecnocril C# Windows Forms.
 * Consulta diretamente `sys_usuarios` + `sys_niveis` e registra auditoria em `sys_audit_log`.
 */

declare(strict_types=1);

final class Auth
{
    private PDO $pdo;
    private array $appConfig;

    public function __construct(PDO $pdo, array $appConfig)
    {
        $this->pdo = $pdo;
        $this->appConfig = $appConfig;
    }

    public static function user(): ?array
    {
        return isset($_SESSION['user']) && is_array($_SESSION['user']) ? $_SESSION['user'] : null;
    }

    public static function check(): bool
    {
        return self::user() !== null;
    }

    public static function isMaster(): bool
    {
        $user = self::user();
        return $user !== null && !empty($user['is_master']);
    }

    public static function can(string $permission): bool
    {
        $user = self::user();
        if ($user === null) {
            return false;
        }
        if (!empty($user['is_master'])) {
            return true;
        }
        $perms = $user['permissoes'] ?? [];
        return !empty($perms[$permission]);
    }

    public static function canAny(array $permissions): bool
    {
        if (self::isMaster()) {
            return true;
        }
        foreach ($permissions as $perm) {
            if (self::can($perm)) {
                return true;
            }
        }
        return false;
    }

    /**
     * Mesma regra de SessaoAtual.IsMaster do WinForms.
     */
    public static function detectMaster(?string $perfilDescricao): bool
    {
        $p = function_exists('mb_strtoupper')
            ? mb_strtoupper(trim((string)$perfilDescricao), 'UTF-8')
            : strtoupper(trim((string)$perfilDescricao));
        return strpos($p, 'NÍVEL 0') !== false
            || strpos($p, 'NIVEL 0') !== false
            || strpos($p, 'TOTAL') !== false
            || strpos($p, 'MASTER') !== false;
    }

    /**
     * Verifica se o perfil possui permissão mínima para visualizar ao menos 1 módulo do Dashboard.
     */
    public static function canAccessDashboard(array $perms, bool $isMaster): bool
    {
        if ($isMaster) {
            return true;
        }
        foreach (['financeiro', 'creceber', 'cpagar', 'produtividade', 'consumo', 'proposta', 'estoque', 'formulacao', 'folha', 'utilitario'] as $k) {
            if (!empty($perms[$k])) {
                return true;
            }
        }
        return false;
    }

    public function isLockedOut(): int
    {
        $until = (int)($_SESSION['login_lockout_until'] ?? 0);
        if ($until > time()) {
            return $until - time();
        }
        unset($_SESSION['login_lockout_until']);
        return 0;
    }

    /**
     * Autentica usando `sys_usuarios` + `sys_niveis` (100% compatível com FrmLogin.cs).
     * Faz upgrade transparente de senha legada Paradox para PBKDF2-SHA256 no primeiro login web.
     */
    public function attemptLogin(string $login, string $password, ?string $confirmNewPassword = null): array
    {
        $lockRemaining = $this->isLockedOut();
        if ($lockRemaining > 0) {
            return [
                'ok' => false,
                'code' => 'LOCKED',
                'message' => sprintf(
                    'Número máximo de tentativas excedido. Aguarde %d segundo(s) para tentar novamente.',
                    $lockRemaining
                ),
            ];
        }

        $login = trim($login);
        if ($login === '' || $password === '') {
            return ['ok' => false, 'code' => 'VALIDATION', 'message' => 'Informe usuário e senha para entrar no painel.'];
        }

        $sql = "
            SELECT
                u.codacesso,
                u.usuario,
                u.senha,
                u.nivel,
                u.codnivel,
                n.descricao AS perfil_descricao,
                n.cadastro,
                n.proposta,
                n.creceber,
                n.cpagar,
                n.utilitario,
                n.produtividade,
                n.estoque,
                n.consumo,
                n.formulacao,
                n.financeiro,
                n.folha
            FROM sys_usuarios u
            LEFT JOIN sys_niveis n ON n.codnivel = u.codnivel
            WHERE UPPER(TRIM(u.usuario)) = UPPER(TRIM(:login))
            LIMIT 1
        ";

        $stmt = $this->pdo->prepare($sql);
        $stmt->execute([':login' => $login]);
        $row = $stmt->fetch();

        if (!$row) {
            return $this->registerSessionFailure('Usuário ou senha inválidos.');
        }

        $storedPassword = (string)($row['senha'] ?? '');
        $codAcesso = (int)$row['codacesso'];
        $usuarioLogin = trim((string)$row['usuario']);

        // Caso exista usuário sem senha cadastrada, exige definição segura de senha inicial
        if (trim($storedPassword) === '') {
            if ($confirmNewPassword === null) {
                return [
                    'ok' => false,
                    'code' => 'FIRST_ACCESS',
                    'message' => 'Usuário sem senha definida. Cadastre e confirme sua nova senha (mínimo 6 caracteres) para continuar.',
                ];
            }
            if (strlen($password) < 6) {
                return [
                    'ok' => false,
                    'code' => 'FIRST_ACCESS',
                    'message' => 'A nova senha deve ter pelo menos 6 caracteres.',
                ];
            }
            if (!hash_equals($password, $confirmNewPassword)) {
                return [
                    'ok' => false,
                    'code' => 'FIRST_ACCESS',
                    'message' => 'A confirmação de senha não confere.',
                ];
            }

            $novoHash = PasswordHasher::hash($password);
            $upd = $this->pdo->prepare("UPDATE sys_usuarios SET senha = :hash WHERE codacesso = :id");
            $upd->execute([':hash' => $novoHash, ':id' => $codAcesso]);
            $this->logAction($usuarioLogin, 'Segurança', 'DEFINICAO_SENHA_INICIAL_WEB', 'Senha inicial gravada em PBKDF2-SHA256');
        } else {
            $needsRehash = false;
            if (!PasswordHasher::verify($password, $storedPassword, $needsRehash)) {
                $this->logAction($usuarioLogin, 'Segurança', 'LOGIN_WEB_FALHA', 'Senha incorreta no Dashboard Online');
                return $this->registerSessionFailure('Usuário ou senha inválidos.');
            }

            // Upgrade transparente de senha legada (Paradox) para PBKDF2-SHA256
            if ($needsRehash) {
                try {
                    $novoHash = PasswordHasher::hash($password);
                    $upd = $this->pdo->prepare("UPDATE sys_usuarios SET senha = :hash WHERE codacesso = :id");
                    $upd->execute([':hash' => $novoHash, ':id' => $codAcesso]);
                } catch (Throwable $e) {
                    // Mantém login mesmo se usuário MySQL for somente leitura
                }
            }
        }

        $perfilDesc = trim((string)($row['perfil_descricao'] ?? ''));
        if ($perfilDesc === '') {
            $perfilDesc = trim((string)($row['nivel'] ?? 'Usuário'));
        }
        $isMaster = self::detectMaster($perfilDesc) || self::detectMaster((string)($row['nivel'] ?? ''));

        $perms = [
            'cadastro'      => $isMaster || (int)($row['cadastro'] ?? 0) === 1,
            'proposta'      => $isMaster || (int)($row['proposta'] ?? 0) === 1,
            'creceber'      => $isMaster || (int)($row['creceber'] ?? 0) === 1,
            'cpagar'        => $isMaster || (int)($row['cpagar'] ?? 0) === 1,
            'utilitario'    => $isMaster || (int)($row['utilitario'] ?? 0) === 1,
            'produtividade' => $isMaster || (int)($row['produtividade'] ?? 0) === 1,
            'estoque'       => $isMaster || (int)($row['estoque'] ?? 0) === 1,
            'consumo'       => $isMaster || (int)($row['consumo'] ?? 0) === 1,
            'formulacao'    => $isMaster || (int)($row['formulacao'] ?? 0) === 1,
            'financeiro'    => $isMaster || (int)($row['financeiro'] ?? 0) === 1,
            'folha'         => $isMaster || (int)($row['folha'] ?? 0) === 1,
        ];

        if (!self::canAccessDashboard($perms, $isMaster)) {
            $this->logAction($usuarioLogin, 'Segurança', 'LOGIN_WEB_NEGADO', 'Perfil sem permissão para o Dashboard Gerencial');
            return [
                'ok' => false,
                'code' => 'FORBIDDEN',
                'message' => 'Seu perfil não possui permissão para acessar o Dashboard Gerencial.',
            ];
        }

        $this->logAction($usuarioLogin, 'Dashboard Web', 'LOGIN_WEB', sprintf('Acesso ao Painel Gerencial | Perfil: %s', $perfilDesc));

        session_regenerate_id(true);
        unset($_SESSION['login_attempts'], $_SESSION['login_lockout_until']);

        $_SESSION['user'] = [
            'id' => $codAcesso,
            'login' => $usuarioLogin,
            'nome' => $usuarioLogin,
            'codnivel' => $row['codnivel'] !== null ? (int)$row['codnivel'] : null,
            'perfil' => $perfilDesc,
            'is_master' => $isMaster,
            'permissoes' => $perms,
        ];
        $_SESSION['csrf_token'] = bin2hex(random_bytes(32));

        return [
            'ok' => true,
            'code' => 'OK',
            'user' => $_SESSION['user'],
        ];
    }

    public function logout(): void
    {
        $user = self::user();
        if ($user !== null) {
            try {
                $this->logAction((string)$user['login'], 'Dashboard Web', 'LOGOUT_WEB', 'Encerramento de sessão no Dashboard Online');
            } catch (Throwable $e) {
                // Não bloqueia logout em caso de falha pontual do banco
            }
        }

        $_SESSION = [];
        if (ini_get('session.use_cookies')) {
            $params = session_get_cookie_params();
            setcookie(
                session_name(),
                '',
                time() - 42000,
                $params['path'] ?? '/',
                $params['domain'] ?? '',
                (bool)($params['secure'] ?? false),
                (bool)($params['httponly'] ?? true)
            );
        }
        session_destroy();
    }

    private function registerSessionFailure(string $baseMessage): array
    {
        $max = (int)($this->appConfig['max_login_attempts'] ?? 3);
        $lockSeconds = (int)($this->appConfig['lockout_seconds'] ?? 300);

        $attempts = ((int)($_SESSION['login_attempts'] ?? 0)) + 1;
        $_SESSION['login_attempts'] = $attempts;

        if ($attempts >= $max) {
            $_SESSION['login_lockout_until'] = time() + $lockSeconds;
            $_SESSION['login_attempts'] = 0;
            return [
                'ok' => false,
                'code' => 'LOCKED',
                'message' => sprintf(
                    'Número máximo de %d tentativas atingido. Acesso temporariamente bloqueado por %d minutos.',
                    $max,
                    (int)ceil($lockSeconds / 60)
                ),
            ];
        }

        return [
            'ok' => false,
            'code' => 'INVALID',
            'message' => sprintf('%s Tentativa %d de %d.', $baseMessage, $attempts, $max),
        ];
    }

    public function logAction(string $usuario, string $modulo, string $acao, ?string $detalhes = null): void
    {
        try {
            $ip = $_SERVER['REMOTE_ADDR'] ?? '';
            $detalheFinal = trim(($detalhes ?? '') . ($ip !== '' ? " | IP: {$ip}" : ''));

            $stmt = $this->pdo->prepare("
                INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes)
                VALUES (:usuario, :modulo, :acao, :detalhes)
            ");
            $stmt->execute([
                ':usuario' => $usuario,
                ':modulo' => $modulo,
                ':acao' => $acao,
                ':detalhes' => $detalheFinal !== '' ? $detalheFinal : null,
            ]);
        } catch (Throwable $e) {
            // Falha na gravação de log não interrompe operação principal
        }
    }
}
