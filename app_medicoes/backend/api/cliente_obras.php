<?php
declare(strict_types=1);
require_once __DIR__ . '/../app/bootstrap.php';
api_send_cors_headers();
api_register_shutdown(!empty($config['app']['debug']));

try {
    $pdo = Database::connect($config['db']);
    $svc = new ClienteAppService($pdo, $config['app']);
    $cliente = $svc->requireCliente();

    $method = strtoupper((string)($_SERVER['REQUEST_METHOD'] ?? 'GET'));
    $action = strtolower(trim((string)($_GET['action'] ?? '')));

    if ($method === 'GET' && $action === 'catalogo') {
        api_json(['ok' => true, 'data' => $svc->listarCatalogoProdutos((string)($_GET['q'] ?? ''))]);
    }
    if ($method === 'GET') {
        $id = isset($_GET['id']) ? (int)$_GET['id'] : 0;
        if ($id > 0) {
            api_json(['ok' => true, 'data' => $svc->obterObraDoCliente((int)$cliente['id'], $id)]);
        }
        api_json(['ok' => true, 'user' => $cliente, 'data' => $svc->listarObrasDoCliente((int)$cliente['id'])]);
    }
    if ($method === 'POST' || $method === 'PUT') {
        $body = api_read_json_body();
        $res = $svc->salvarObraDoCliente((int)$cliente['id'], (string)$cliente['email'], $body);
        $msg = !empty($body['enviar_tecnocril'])
            ? 'Obra e medição enviadas para a Tecnocril! Em breve você receberá seu orçamento.'
            : 'Rascunho da obra salvo com sucesso!';
        api_json(['ok' => true, 'message' => $msg, 'data' => $res]);
    }
    if ($method === 'DELETE') {
        $id = isset($_GET['id']) ? (int)$_GET['id'] : 0;
        $svc->excluirObraDoCliente((int)$cliente['id'], $id);
        api_json(['ok' => true, 'message' => 'Obra excluída.']);
    }
    api_json(['ok' => false, 'message' => 'Método não suportado.'], 405);
} catch (InvalidArgumentException $e) {
    api_json(['ok' => false, 'message' => $e->getMessage()], 400);
} catch (Throwable $e) {
    api_json(['ok' => false, 'message' => Database::friendlyError($e, (string)($config['db']['host'] ?? ''), !empty($config['app']['debug']))], 500);
}
