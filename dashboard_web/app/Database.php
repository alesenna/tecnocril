<?php
/**
 * Conexão PDO MySQL 8.0 / MariaDB (utf8mb4) com Prepared Statements nativos obrigatórios
 * e timeout controlado (evita travamento acima do max_execution_time na KingHost).
 */

declare(strict_types=1);

final class Database
{
    private static ?PDO $instance = null;

    public static function connect(array $dbConfig): PDO
    {
        if (self::$instance !== null) {
            return self::$instance;
        }

        if (!extension_loaded('pdo_mysql')) {
            throw new RuntimeException('Extensão PHP pdo_mysql não está habilitada neste servidor.');
        }

        $host = trim((string)($dbConfig['host'] ?? 'localhost'));
        $port = (int)($dbConfig['port'] ?? 3306);
        $database = trim((string)($dbConfig['database'] ?? 'tecnocril'));
        $charset = trim((string)($dbConfig['charset'] ?? 'utf8mb4'));
        $username = (string)($dbConfig['username'] ?? '');
        $password = (string)($dbConfig['password'] ?? '');
        $timeout = (int)($dbConfig['timeout'] ?? 8);

        $dsn = sprintf('mysql:host=%s;port=%d;dbname=%s;charset=%s', $host, $port, $database, $charset);

        $options = [
            PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
            PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
            PDO::ATTR_EMULATE_PREPARES => false,
            PDO::ATTR_TIMEOUT => max(3, min(20, $timeout)),
        ];

        if (defined('PDO::MYSQL_ATTR_INIT_COMMAND')) {
            $options[PDO::MYSQL_ATTR_INIT_COMMAND] = 'SET NAMES utf8mb4';
        }

        if (!empty($dbConfig['ssl_ca']) && is_file((string)$dbConfig['ssl_ca']) && defined('PDO::MYSQL_ATTR_SSL_CA')) {
            $options[PDO::MYSQL_ATTR_SSL_CA] = (string)$dbConfig['ssl_ca'];
        }

        self::$instance = new PDO($dsn, $username, $password, $options);
        return self::$instance;
    }

    /**
     * Traduz códigos SQLSTATE/MySQL em mensagens claras sem expor senhas.
     */
    public static function friendlyErrorMessage(Throwable $e, string $host, bool $debug = false): string
    {
        $raw = $e->getMessage();
        if ($debug) {
            return 'Erro de banco de dados: ' . $raw;
        }

        $low = strtolower($raw);
        if (strpos($low, 'pdo_mysql') !== false || strpos($low, 'could not find driver') !== false) {
            return 'A extensão PHP pdo_mysql não está ativa no servidor. Ative pdo_mysql no painel PHP da KingHost.';
        }
        if (strpos($low, '1045') !== false || strpos($low, 'access denied') !== false) {
            return sprintf('Acesso negado pelo MySQL (%s). Verifique usuário, senha e permissões de acesso remoto em config.php.', $host);
        }
        if (strpos($low, '1049') !== false || strpos($low, 'unknown database') !== false) {
            return sprintf('Banco de dados não encontrado no servidor MySQL (%s). Confira o campo database em config.php.', $host);
        }
        if (
            strpos($low, '2002') !== false
            || strpos($low, 'timed out') !== false
            || strpos($low, 'connection refused') !== false
            || strpos($low, 'getaddrinfo') !== false
            || strpos($low, 'no such host') !== false
        ) {
            return sprintf('Não foi possível alcançar o servidor MySQL (%s:3306). Confirme o host MySQL no Painel KingHost e se o IP tem liberação de acesso.', $host);
        }
        if (strpos($low, '1146') !== false || strpos($low, "doesn't exist") !== false) {
            return 'Tabela do sistema não encontrada no banco MySQL: ' . $raw;
        }
        if (strpos($low, '1054') !== false || strpos($low, 'unknown column') !== false) {
            return 'Coluna SQL não encontrada no banco: ' . $raw;
        }
        if (strpos($low, '1055') !== false || strpos($low, 'only_full_group_by') !== false || strpos($low, '1247') !== false) {
            return 'Erro de agrupamento/ordenação SQL: ' . $raw;
        }
        if (strpos($low, '1064') !== false || strpos($low, 'syntax error') !== false || strpos($low, 'sqlstate') !== false) {
            return 'Erro SQL no servidor MySQL: ' . $raw;
        }

        return sprintf('Erro interno (%s): %s', get_class($e), $raw);
    }
}
