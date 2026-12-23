<?php
/**
 * Endpoint REST de Logout (POST com validação CSRF)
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
    json_response(['ok' => false, 'message' => 'Token CSRF inválido.'], 419);
}

try {
    if (!$configMissing) {
        $pdo = Database::connect($config['db']);
        $auth = new Auth($pdo, $config['app']);
        $auth->logout();
    } else {
        $_SESSION = [];
        session_destroy();
    }
} catch (Throwable $e) {
    $_SESSION = [];
    session_destroy();
}

json_response(['ok' => true]);
