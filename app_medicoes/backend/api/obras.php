<?php
declare(strict_types=1);
require_once __DIR__ . '/../app/bootstrap.php';
api_send_cors_headers();
api_register_shutdown(!empty($config['app']['debug']));

try {
    $pdo = Database::connect($config['db']);
    $auth = new TokenAuth($pdo, $config['app']);
    $auth->requireUser();

    $svc = new MedicaoService($pdo);
    $codProposta = isset($_GET['codproposta']) ? (int)$_GET['codproposta'] : 0;
    if ($codProposta > 0) {
        api_json(['ok' => true, 'data' => $svc->obterMateriaisELocaisObra($codProposta)]);
    }

    $busca = (string)($_GET['q'] ?? '');
    api_json(['ok' => true, 'data' => $svc->listarObrasPedidos($busca)]);
} catch (Throwable $e) {
    api_json(['ok' => false, 'message' => Database::friendlyError($e, (string)($config['db']['host'] ?? ''), !empty($config['app']['debug']))], 500);
}
