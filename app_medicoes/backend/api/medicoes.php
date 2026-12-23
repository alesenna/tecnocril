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

    $method = strtoupper((string)($_SERVER['REQUEST_METHOD'] ?? 'GET'));

    if ($method === 'GET') {
        $id = isset($_GET['id']) ? (int)$_GET['id'] : 0;
        if ($id > 0) {
            api_json(['ok' => true, 'data' => $svc->obterMedicaoObra($id)]);
        }
        $codProp = isset($_GET['codproposta']) && $_GET['codproposta'] !== '' ? (int)$_GET['codproposta'] : null;
        $busca = (string)($_GET['q'] ?? '');
        api_json(['ok' => true, 'data' => $svc->listarMedicoesObra($codProp, $busca)]);
    }

    if ($method === 'POST' || $method === 'PUT') {
        $body = api_read_json_body();
        $salva = $svc->salvarMedicaoObra($body, (string)$user['login']);
        api_json(['ok' => true, 'message' => 'Medição salva e evolução da obra atualizada!', 'data' => $salva]);
    }

    if ($method === 'DELETE') {
        $id = isset($_GET['id']) ? (int)$_GET['id'] : (int)(api_read_json_body()['id'] ?? 0);
        if ($id <= 0) {
            api_json(['ok' => false, 'message' => 'Informe o código da medição para excluir.'], 400);
        }
        $svc->excluirMedicaoObra($id, (string)$user['login']);
        api_json(['ok' => true, 'message' => 'Medição excluída com sucesso.']);
    }

    api_json(['ok' => false, 'message' => 'Método não suportado.'], 405);
} catch (InvalidArgumentException $e) {
    api_json(['ok' => false, 'message' => $e->getMessage()], 400);
} catch (Throwable $e) {
    api_json(['ok' => false, 'message' => Database::friendlyError($e, (string)($config['db']['host'] ?? ''), !empty($config['app']['debug']))], 500);
}
