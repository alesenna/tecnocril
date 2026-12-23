<?php
/**
 * Conexão PDO MySQL 8.0 (utf8mb4) compartilhada pelo App Android de Medições Tecnocril.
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
        $timeout = (int)($dbConfig['timeout'] ?? 10);

        $dsn = sprintf('mysql:host=%s;port=%d;dbname=%s;charset=%s', $host, $port, $database, $charset);
        $options = [
            PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
            PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
            PDO::ATTR_EMULATE_PREPARES => false,
            PDO::ATTR_TIMEOUT => max(3, min(20, $timeout)),
        ];

        if (defined('PDO::MYSQL_ATTR_INIT_COMMAND')) {
            $options[PDO::MYSQL_ATTR_INIT_COMMAND] = 'SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci';
        }
        if (!empty($dbConfig['ssl_ca']) && is_file((string)$dbConfig['ssl_ca']) && defined('PDO::MYSQL_ATTR_SSL_CA')) {
            $options[PDO::MYSQL_ATTR_SSL_CA] = (string)$dbConfig['ssl_ca'];
        }

        self::$instance = new PDO($dsn, $username, $password, $options);
        return self::$instance;
    }

    public static function friendlyError(Throwable $e, string $host, bool $debug = false): string
    {
        if ($debug) {
            return $e->getMessage();
        }
        $low = strtolower($e->getMessage());
        if (strpos($low, '1045') !== false || strpos($low, 'access denied') !== false) {
            return "Acesso negado ao MySQL ({$host}). Confira usuário e senha em config.php.";
        }
        if (strpos($low, '1049') !== false || strpos($low, 'unknown database') !== false) {
            return "Banco de dados não encontrado em {$host}. Confira config.php.";
        }
        if (strpos($low, '2002') !== false || strpos($low, 'timed out') !== false || strpos($low, 'refused') !== false) {
            return "Não foi possível conectar ao servidor MySQL ({$host}).";
        }
        return $e->getMessage();
    }
}
