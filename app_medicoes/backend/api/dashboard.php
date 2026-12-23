<?php
declare(strict_types=1);
require_once __DIR__ . '/../app/bootstrap.php';
api_send_cors_headers();
api_register_shutdown(!empty($config['app']['debug']));

try {
    $pdo = Database::connect($config['db']);
    $auth = new TokenAuth($pdo, $config['app']);
    $user = $auth->requireUser();

    $svc = new MedicaoService($pdo);
    $status = (string)($_GET['status'] ?? 'ANDAMENTO');
    $busca = (string)($_GET['q'] ?? '');
    $data = $svc->getDashboard($status, $busca);
    api_json(['ok' => true, 'user' => $user, 'data' => $data]);
} catch (Throwable $e) {
    api_json(['ok' => false, 'message' => Database::friendlyError($e, (string)($config['db']['host'] ?? ''), !empty($config['app']['debug']))], 500);
}
