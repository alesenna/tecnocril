<?php
/**
 * Bootstrap central do Dashboard Online Tecnocril.
 * Carrega configuração, timezone, sessão segura para subpasta (/dashboard),
 * helpers CSRF/JSON e carregamento de classes sem necessidade de Composer.
 * Compatível com PHP 7.4, 8.0, 8.1, 8.2, 8.3 e 8.4 (Revenda KingHost).
 */

declare(strict_types=1);

if (ob_get_level() === 0) {
    ob_start();
}

define('APP_ROOT', dirname(__DIR__));

$configPath = APP_ROOT . DIRECTORY_SEPARATOR . 'config.php';
$configMissing = !is_file($configPath);
$config = $configMissing
    ? require APP_ROOT . DIRECTORY_SEPARATOR . 'config.example.php'
    : require $configPath;

date_default_timezone_set($config['app']['timezone'] ?? 'America/Sao_Paulo');

if (!empty($config['app']['debug'])) {
    ini_set('display_errors', '1');
    error_reporting(E_ALL);
} else {
    ini_set('display_errors', '0');
    error_reporting(E_ALL & ~E_DEPRECATED & ~E_NOTICE & ~E_WARNING);
}

/**
 * Detecta HTTPS nativo ou via reverse proxy (KingHost / Cloudflare).
 */
function app_is_https(): bool
{
    if (!empty($_SERVER['HTTPS']) && strtolower((string)$_SERVER['HTTPS']) !== 'off') {
        return true;
    }
    if (!empty($_SERVER['HTTP_X_FORWARDED_PROTO']) && strtolower((string)$_SERVER['HTTP_X_FORWARDED_PROTO']) === 'https') {
        return true;
    }
    return ((int)($_SERVER['SERVER_PORT'] ?? 80)) === 443;
}

/**
 * Calcula dinamicamente o caminho base da subpasta (ex.: /dashboard).
 * Permite publicar em http://www.tecnocrilonline.com.br/dashboard ou qualquer outra subpasta.
 */
function app_base_path(): string
{
    $scriptName = str_replace('\\', '/', (string)($_SERVER['SCRIPT_NAME'] ?? '/index.php'));
    $dir = dirname($scriptName);
    if (preg_match('#/api$#i', $dir)) {
        $dir = dirname($dir);
    }
    $dir = rtrim($dir, '/');
    return ($dir === '.' || $dir === '/') ? '' : $dir;
}

function app_start_session(array $appConfig): void
{
    if (session_status() === PHP_SESSION_ACTIVE) {
        return;
    }

    $cookiePath = app_base_path();
    $cookiePath = $cookiePath === '' ? '/' : $cookiePath . '/';

    session_name('TECNOCRIL_DASH_SID');
    session_set_cookie_params([
        'lifetime' => 0,
        'path' => $cookiePath,
        'domain' => '',
        'secure' => app_is_https(),
        'httponly' => true,
        'samesite' => 'Lax',
    ]);

    @session_start();

    $timeout = (int)($appConfig['session_timeout'] ?? 1800);
    if (isset($_SESSION['last_activity']) && (time() - (int)$_SESSION['last_activity']) > $timeout) {
        $_SESSION = [];
        @session_regenerate_id(true);
    }
    $_SESSION['last_activity'] = time();

    if (empty($_SESSION['csrf_token'])) {
        $_SESSION['csrf_token'] = bin2hex(random_bytes(32));
    }
}

app_start_session($config['app']);

require_once __DIR__ . '/Database.php';
require_once __DIR__ . '/PasswordHasher.php';
require_once __DIR__ . '/Auth.php';
require_once __DIR__ . '/DashboardService.php';

function csrf_token(): string
{
    return (string)($_SESSION['csrf_token'] ?? '');
}

function verify_csrf(?string $token): bool
{
    if ($token === null || $token === '' || empty($_SESSION['csrf_token'])) {
        return false;
    }
    return hash_equals((string)$_SESSION['csrf_token'], $token);
}

function json_response(array $payload, int $statusCode = 200): void
{
    while (ob_get_level() > 0) {
        ob_end_clean();
    }
    http_response_code($statusCode);
    header('Content-Type: application/json; charset=utf-8');
    header('Cache-Control: no-store, no-cache, must-revalidate, max-age=0');

    $flags = JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES;
    if (defined('JSON_INVALID_UTF8_SUBSTITUTE')) {
        $flags |= JSON_INVALID_UTF8_SUBSTITUTE;
    }
    if (defined('JSON_PARTIAL_OUTPUT_ON_ERROR')) {
        $flags |= JSON_PARTIAL_OUTPUT_ON_ERROR;
    }

    $json = json_encode($payload, $flags);
    if ($json === false) {
        http_response_code(500);
        $json = '{"ok":false,"code":"JSON_ERROR","message":"Erro ao codificar resposta JSON do servidor."}';
    }
    echo $json;
    exit;
}

/**
 * Garante resposta JSON limpa mesmo em caso de erro fatal/timeout nos endpoints /api/*.php.
 */
function api_register_shutdown_handler(bool $debug = false): void
{
    register_shutdown_function(static function () use ($debug): void {
        $err = error_get_last();
        if ($err === null) {
            return;
        }
        $fatalTypes = [E_ERROR, E_PARSE, E_CORE_ERROR, E_COMPILE_ERROR, E_USER_ERROR];
        if (!in_array($err['type'], $fatalTypes, true)) {
            return;
        }
        while (ob_get_level() > 0) {
            ob_end_clean();
        }
        if (!headers_sent()) {
            http_response_code(500);
            header('Content-Type: application/json; charset=utf-8');
            header('Cache-Control: no-store, no-cache, must-revalidate, max-age=0');
        }
        $msg = $debug
            ? sprintf('Erro fatal PHP: %s em %s:%d', $err['message'], basename((string)$err['file']), (int)$err['line'])
            : 'Erro interno no servidor PHP (verifique a versão do PHP >= 7.4/8.1 e a conexão MySQL na KingHost).';
        echo json_encode(['ok' => false, 'code' => 'FATAL_ERROR', 'message' => $msg], JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES);
    });
}

function h(?string $value): string
{
    return htmlspecialchars((string)$value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}
