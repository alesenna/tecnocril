<?php
/**
 * Endpoint REST de Autenticação — Tecnocril Dashboard Online (POST Form ou JSON)
 */

declare(strict_types=1);

require_once __DIR__ . '/../app/bootstrap.php';
api_register_shutdown_handler(!empty($config['app']['debug']));

if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    json_response(['ok' => false, 'message' => 'Método não permitido.'], 405);
}

$input = $_POST;
if (empty($input)) {
    $raw = file_get_contents('php://input');
    $decoded = json_decode($raw ?: '', true);
    if (is_array($decoded)) {
        $input = $decoded;
    }
}

$csrf = (string)($_SERVER['HTTP_X_CSRF_TOKEN'] ?? ($input['csrf_token'] ?? ''));
if (!verify_csrf($csrf)) {
    json_response([
        'ok' => false,
        'code' => 'CSRF',
        'message' => 'Sessão expirada ou cookie bloqueado. Atualize a página e tente novamente.',
        'csrf_token' => csrf_token(),
    ], 419);
}

if ($configMissing) {
    json_response([
        'ok' => false,
        'code' => 'CONFIG',
        'message' => 'Arquivo config.php ainda não configurado no servidor. Copie config.example.php para config.php e informe as credenciais do MySQL.',
    ], 500);
}

try {
    $pdo = Database::connect($config['db']);
    $auth = new Auth($pdo, $config['app']);

    $login = (string)($input['login'] ?? '');
    $senha = (string)($input['senha'] ?? '');
    $confirmar = array_key_exists('confirmar_senha', $input) && $input['confirmar_senha'] !== ''
        ? (string)$input['confirmar_senha']
        : null;

    $result = $auth->attemptLogin($login, $senha, $confirmar);
    $status = $result['ok'] ? 200 : ($result['code'] === 'LOCKED' ? 429 : ($result['code'] === 'FORBIDDEN' ? 403 : 401));
    if ($result['code'] === 'FIRST_ACCESS') {
        $status = 200;
    }
    $result['csrf_token'] = csrf_token();
    json_response($result, $status);
} catch (Throwable $e) {
    error_log('[Tecnocril Dashboard][login] ' . $e->getMessage());
    $host = (string)($config['db']['host'] ?? 'MySQL');
    $msg = Database::friendlyErrorMessage($e, $host, !empty($config['app']['debug']));
    json_response(['ok' => false, 'code' => 'DB_ERROR', 'message' => $msg, 'csrf_token' => csrf_token()], 500);
}
