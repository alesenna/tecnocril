<?php
/**
 * Endpoint REST do Dashboard Gerencial Tecnocril (Diretoria e Gerência Financeira).
 * Exige sessão autenticada e valida permissões por módulo (sys_niveis).
 * Compatível com PHP 7.4 e PHP 8.x (Revenda KingHost).
 */

declare(strict_types=1);

require_once __DIR__ . '/../app/bootstrap.php';
api_register_shutdown_handler(!empty($config['app']['debug']));

if (!Auth::check()) {
    json_response(['ok' => false, 'code' => 'UNAUTHENTICATED', 'message' => 'Sessão expirada. Faça login novamente.'], 401);
}

$section = strtolower(trim((string)($_GET['section'] ?? 'executivo')));
$filters = DashboardService::normalizeFilters(
    $_GET['data_ini'] ?? null,
    $_GET['data_fim'] ?? null,
    $_GET['origem'] ?? 'PRODUCAO'
);

$allowed = false;
switch ($section) {
    case 'executivo':
        $allowed = Auth::canAny(['financeiro', 'creceber', 'cpagar', 'produtividade', 'consumo', 'proposta']);
        break;
    case 'financeiro':
    case 'titulos':
    case 'caixa':
        $allowed = Auth::canAny(['financeiro', 'creceber', 'cpagar']);
        break;
    case 'obras':
    case 'obra_detalhe':
        $allowed = Auth::canAny(['produtividade', 'consumo', 'financeiro', 'creceber']);
        break;
    case 'operacional':
        $allowed = Auth::canAny(['proposta', 'estoque', 'formulacao', 'folha', 'produtividade', 'financeiro']);
        break;
    case 'auditoria':
        $allowed = Auth::can('utilitario');
        break;
}

if (!$allowed) {
    json_response(['ok' => false, 'code' => 'FORBIDDEN', 'message' => 'Seu perfil não tem permissão para acessar esta visão.'], 403);
}

try {
    $pdo = Database::connect($config['db']);
    $service = new DashboardService($pdo);

    switch ($section) {
        case 'executivo':
            $data = $service->getExecutiveOverview(
                $filters['data_ini'],
                $filters['data_fim'],
                $filters['incluir_arquivo']
            );
            break;

        case 'financeiro':
            $data = $service->getFinanceiro(
                $filters['data_ini'],
                $filters['data_fim'],
                $filters['incluir_arquivo']
            );
            break;

        case 'titulos':
            $data = [
                'itens' => $service->pesquisarTitulos(
                    (string)($_GET['carteira'] ?? 'RECEBER'),
                    $filters['data_ini'],
                    $filters['data_fim'],
                    $filters['incluir_arquivo'],
                    ((string)($_GET['por_pagamento'] ?? '0')) === '1',
                    (string)($_GET['status'] ?? ''),
                    (string)($_GET['busca'] ?? ''),
                    (int)($_GET['limite'] ?? 150)
                ),
            ];
            break;

        case 'caixa':
            $data = $service->getFluxoCaixa(
                $filters['data_ini'],
                $filters['data_fim'],
                (string)($_GET['tipo'] ?? ''),
                (string)($_GET['busca'] ?? ''),
                (int)($_GET['horizonte'] ?? 90)
            );
            break;

        case 'obras':
            $data = $service->getObras(
                $filters['data_ini'],
                $filters['data_fim'],
                $filters['incluir_arquivo'],
                (string)($_GET['posicao'] ?? ''),
                (string)($_GET['busca'] ?? ''),
                isset($_GET['obra_id']) && $_GET['obra_id'] !== '' ? (int)$_GET['obra_id'] : null
            );
            break;

        case 'obra_detalhe':
            $data = [
                'obra_detalhe' => $service->getObraDetalhe((int)($_GET['obra_id'] ?? 0)),
            ];
            break;

        case 'operacional':
            $data = $service->getOperacional(
                $filters['data_ini'],
                $filters['data_fim'],
                $filters['incluir_arquivo']
            );
            break;

        case 'auditoria':
            $data = $service->getAuditoria(
                (string)($_GET['busca'] ?? ''),
                (string)($_GET['modulo'] ?? '')
            );
            break;

        default:
            json_response(['ok' => false, 'code' => 'NOT_FOUND', 'message' => 'Seção inválida.'], 404);
    }

    json_response(['ok' => true, 'section' => $section, 'data' => $data]);
} catch (Throwable $e) {
    error_log(sprintf('[Tecnocril Dashboard][%s] %s', $section, $e->getMessage()));
    $host = (string)($config['db']['host'] ?? 'MySQL');
    $msg = !empty($config['app']['debug'])
        ? '[' . $section . '] ' . $e->getMessage()
        : Database::friendlyErrorMessage($e, $host, false);
    json_response(['ok' => false, 'code' => 'SERVER_ERROR', 'message' => $msg], 500);
}
