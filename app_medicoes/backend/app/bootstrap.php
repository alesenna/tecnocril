<?php
/**
 * Bootstrap da API REST do App Android de Medições Tecnocril.
 * Suporta CORS para WebView Android / APK / Emulador e autenticação via Bearer Token.
 */

declare(strict_types=1);

if (ob_get_level() === 0) {
    ob_start();
}

define('MED_APP_ROOT', dirname(__DIR__));

$configPath = MED_APP_ROOT . DIRECTORY_SEPARATOR . 'config.php';
$configMissing = !is_file($configPath);
$config = $configMissing
    ? require MED_APP_ROOT . DIRECTORY_SEPARATOR . 'config.example.php'
    : require $configPath;

date_default_timezone_set($config['app']['timezone'] ?? 'America/Sao_Paulo');

if (!empty($config['app']['debug'])) {
    ini_set('display_errors', '1');
    error_reporting(E_ALL);
} else {
    ini_set('display_errors', '0');
    error_reporting(E_ALL & ~E_DEPRECATED & ~E_NOTICE & ~E_WARNING);
}

require_once __DIR__ . '/Database.php';
require_once __DIR__ . '/PasswordHasher.php';
require_once __DIR__ . '/TokenAuth.php';
require_once __DIR__ . '/MedicaoService.php';
require_once __DIR__ . '/ClienteAppService.php';

function api_send_cors_headers(): void
{
    $origin = $_SERVER['HTTP_ORIGIN'] ?? '*';
    header('Access-Control-Allow-Origin: ' . ($origin !== '' ? $origin : '*'));
    header('Vary: Origin');
    header('Access-Control-Allow-Methods: GET, POST, PUT, DELETE, OPTIONS');
    header('Access-Control-Allow-Headers: Content-Type, Authorization, X-Requested-With');
    header('Access-Control-Max-Age: 86400');

    if (strtoupper((string)($_SERVER['REQUEST_METHOD'] ?? 'GET')) === 'OPTIONS') {
        http_response_code(204);
        exit;
    }
}

function api_json(array $payload, int $statusCode = 200): void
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
    $json = json_encode($payload, $flags);
    if ($json === false) {
        http_response_code(500);
        $json = '{"ok":false,"code":"JSON_ERROR","message":"Erro ao codificar resposta JSON."}';
    }
    echo $json;
    exit;
}

function api_read_json_body(): array
{
    $raw = file_get_contents('php://input');
    if ($raw === false || trim($raw) === '') {
        return [];
    }
    $decoded = json_decode($raw, true);
    return is_array($decoded) ? $decoded : [];
}

function api_get_bearer_token(): ?string
{
    $header = $_SERVER['HTTP_AUTHORIZATION']
        ?? $_SERVER['REDIRECT_HTTP_AUTHORIZATION']
        ?? '';

    if ($header === '' && function_exists('apache_request_headers')) {
        $headers = apache_request_headers();
        foreach ($headers as $k => $v) {
            if (strtolower((string)$k) === 'authorization') {
                $header = (string)$v;
                break;
            }
        }
    }

    if (preg_match('/Bearer\s+(.+)/i', trim($header), $m)) {
        return trim($m[1]);
    }
    if (!empty($_GET['token']) && is_string($_GET['token'])) {
        return trim($_GET['token']);
    }
    return null;
}

function api_register_shutdown(bool $debug = false): void
{
    register_shutdown_function(static function () use ($debug): void {
        $err = error_get_last();
        if ($err === null) {
            return;
        }
        $fatals = [E_ERROR, E_PARSE, E_CORE_ERROR, E_COMPILE_ERROR, E_USER_ERROR];
        if (!in_array($err['type'], $fatals, true)) {
            return;
        }
        while (ob_get_level() > 0) {
            ob_end_clean();
        }
        if (!headers_sent()) {
            http_response_code(500);
            header('Content-Type: application/json; charset=utf-8');
        }
        $msg = $debug
            ? sprintf('Erro fatal PHP: %s (%s:%d)', $err['message'], basename((string)$err['file']), (int)$err['line'])
            : 'Erro interno no servidor PHP.';
        echo json_encode(['ok' => false, 'code' => 'FATAL_ERROR', 'message' => $msg], JSON_UNESCAPED_UNICODE);
    });
}
