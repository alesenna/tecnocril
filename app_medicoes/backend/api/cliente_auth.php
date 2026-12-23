<?php
declare(strict_types=1);
require_once __DIR__ . '/../app/bootstrap.php';
api_send_cors_headers();
api_register_shutdown(!empty($config['app']['debug']));

if (strtoupper((string)($_SERVER['REQUEST_METHOD'] ?? '')) !== 'POST') {
    api_json(['ok' => false, 'message' => 'Use POST.'], 405);
}

try {
    $body = api_read_json_body();
    $action = strtolower(trim((string)($body['action'] ?? 'login')));
    $pdo = Database::connect($config['db']);
    $svc = new ClienteAppService($pdo, $config['app']);

    if ($action === 'register') {
        api_json($svc->registrarCliente($body), 201);
    }
    $res = $svc->loginCliente((string)($body['email'] ?? ''), (string)($body['senha'] ?? ''));
    api_json($res, !empty($res['ok']) ? 200 : 401);
} catch (InvalidArgumentException $e) {
    api_json(['ok' => false, 'message' => $e->getMessage()], 400);
} catch (Throwable $e) {
    api_json(['ok' => false, 'message' => Database::friendlyError($e, (string)($config['db']['host'] ?? ''), !empty($config['app']['debug']))], 500);
}
