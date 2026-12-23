<?php
declare(strict_types=1);
require_once __DIR__ . '/../app/bootstrap.php';
api_send_cors_headers();
api_register_shutdown(!empty($config['app']['debug']));

if ($configMissing) {
    api_json(['ok' => false, 'code' => 'CONFIG_MISSING', 'message' => 'Configure config.php no servidor antes de fazer login.'], 500);
}
if (strtoupper((string)($_SERVER['REQUEST_METHOD'] ?? '')) !== 'POST') {
    api_json(['ok' => false, 'code' => 'METHOD_NOT_ALLOWED', 'message' => 'Use POST para login.'], 405);
}

try {
    $body = api_read_json_body();
    $pdo = Database::connect($config['db']);
    $auth = new TokenAuth($pdo, $config['app']);
    $res = $auth->login((string)($body['usuario'] ?? ''), (string)($body['senha'] ?? ''));
    $status = !empty($res['ok']) ? 200 : (($res['code'] ?? '') === 'FORBIDDEN' ? 403 : 401);
    api_json($res, $status);
} catch (Throwable $e) {
    api_json([
        'ok' => false,
        'code' => 'SERVER_ERROR',
        'message' => Database::friendlyError($e, (string)($config['db']['host'] ?? ''), !empty($config['app']['debug'])),
    ], 500);
}
