<?php
declare(strict_types=1);
require_once __DIR__ . '/../app/bootstrap.php';
api_send_cors_headers();
api_register_shutdown(!empty($config['app']['debug']));

try {
    $pdo = Database::connect($config['db']);
    $auth = new TokenAuth($pdo, $config['app']);
    $auth->requireUser();

    $svc = new ClienteAppService($pdo, $config['app']);
    $status = (string)($_GET['status'] ?? 'ENVIADA');
    api_json(['ok' => true, 'data' => $svc->listarSolicitacoesParaEquipe($status)]);
} catch (Throwable $e) {
    api_json(['ok' => false, 'message' => Database::friendlyError($e, (string)($config['db']['host'] ?? ''), !empty($config['app']['debug']))], 500);
}
