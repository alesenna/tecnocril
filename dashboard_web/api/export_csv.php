<?php
/**
 * Exportação CSV (UTF-8 com BOM compatível com Microsoft Excel PT-BR) dos relatórios gerenciais Tecnocril.
 */

declare(strict_types=1);

require_once __DIR__ . '/../app/bootstrap.php';

if (!Auth::check()) {
    http_response_code(401);
    exit('Sessão expirada. Faça login novamente.');
}

$tipo = strtolower(trim((string)($_GET['tipo'] ?? 'titulos')));
$filters = DashboardService::normalizeFilters(
    $_GET['data_ini'] ?? null,
    $_GET['data_fim'] ?? null,
    $_GET['origem'] ?? 'PRODUCAO'
);

$pode = false;
switch ($tipo) {
    case 'titulos':
    case 'inadimplentes':
    case 'despesas_fixas':
    case 'fluxo':
    case 'projecao':
        $pode = Auth::canAny(['financeiro', 'creceber', 'cpagar']);
        break;
    case 'obras':
        $pode = Auth::canAny(['produtividade', 'consumo', 'financeiro', 'creceber']);
        break;
    case 'estoque_mp':
        $pode = Auth::canAny(['estoque', 'formulacao', 'financeiro']);
        break;
}

if (!$pode) {
    http_response_code(403);
    exit('Sem permissão para exportar este relatório.');
}

try {
    $pdo = Database::connect($config['db']);
    $service = new DashboardService($pdo);

    $filename = sprintf('tecnocril_%s_%s.csv', $tipo, date('Ymd_His'));
    header('Content-Type: text/csv; charset=UTF-8');
    header('Content-Disposition: attachment; filename="' . $filename . '"');
    header('Cache-Control: no-store, no-cache');

    $out = fopen('php://output', 'wb');
    fwrite($out, "\xEF\xBB\xBF");

    $brl = static fn($v): string => number_format((float)($v ?? 0), 2, ',', '.');

    if ($tipo === 'titulos') {
        $carteira = strtoupper(trim((string)($_GET['carteira'] ?? 'RECEBER')));
        $rows = $service->pesquisarTitulos(
            $carteira,
            $filters['data_ini'],
            $filters['data_fim'],
            $filters['incluir_arquivo'],
            ((string)($_GET['por_pagamento'] ?? '0')) === '1',
            (string)($_GET['status'] ?? ''),
            (string)($_GET['busca'] ?? ''),
            1500
        );
        fputcsv($out, ['Carteira', 'Duplicata', 'Pedido/Fat', 'Razão Social', 'Parc.', 'Vencimento', 'Pagamento', 'Valor (R$)', 'Juros (R$)', 'Desconto (R$)', 'Pago (R$)', 'Saldo (R$)', 'Status', 'Local', 'Forma'], ';');
        foreach ($rows as $r) {
            fputcsv($out, [
                $carteira, $r['dupnumero'], $r['codpedido2'], $r['razaosocial'], $r['parcelamento'],
                $r['vencimento'], $r['datapgto'], $brl($r['valor']), $brl($r['juros']),
                $brl($r['desconto']), $brl($r['totalpago']), $brl($r['faltapagar']),
                $r['posicao'], $r['local'], $r['formapgto'],
            ], ';');
        }
    } elseif ($tipo === 'inadimplentes') {
        $fin = $service->getFinanceiro($filters['data_ini'], $filters['data_fim'], $filters['incluir_arquivo']);
        fputcsv($out, ['Cliente', 'Qtd Títulos Vencidos', 'Vencimento Mais Antigo', 'Maior Atraso (dias)', 'Valor Vencido (R$)'], ';');
        foreach ($fin['top_inadimplentes'] as $r) {
            fputcsv($out, [$r['cliente'], $r['qtd_titulos'], $r['vencimento_mais_antigo'], $r['maior_atraso_dias'], $brl($r['valor_vencido'])], ';');
        }
    } elseif ($tipo === 'despesas_fixas') {
        $fin = $service->getFinanceiro($filters['data_ini'], $filters['data_fim'], $filters['incluir_arquivo']);
        fputcsv($out, ['Código', 'Descrição', 'Mês Ref.', 'Vencimento', 'Pagamento', 'Valor (R$)', 'Valor Pago (R$)', 'Posição'], ';');
        foreach ($fin['despesas_fixas'] as $r) {
            fputcsv($out, [$r['coddespfixa'], $r['descricao'], $r['mes'], $r['vencimento'], $r['datapagamento'], $brl($r['valor']), $brl($r['valorpago']), $r['posicao']], ';');
        }
    } elseif ($tipo === 'fluxo') {
        $cx = $service->getFluxoCaixa(
            $filters['data_ini'],
            $filters['data_fim'],
            (string)($_GET['tipo_fluxo'] ?? ''),
            (string)($_GET['busca'] ?? ''),
            (int)($_GET['horizonte'] ?? 90)
        );
        fputcsv($out, ['ID', 'Data', 'Origem', 'Descrição', 'Usuário', 'Entrada (R$)', 'Saída (R$)', 'Saldo Acumulado (R$)', 'Observação'], ';');
        foreach ($cx['movimentos'] as $m) {
            fputcsv($out, [
                $m['codfluxo'], $m['data'], $m['tipocontrole'], $m['descricao'], $m['usuario'],
                $brl($m['entrada']), $brl($m['saida']), $brl($m['saldo_posterior']), $m['obs'],
            ], ';');
        }
    } elseif ($tipo === 'projecao') {
        $cx = $service->getFluxoCaixa($filters['data_ini'], $filters['data_fim'], '', '', (int)($_GET['horizonte'] ?? 90));
        fputcsv($out, ['Data', 'Entradas Previstas (R$)', 'Saídas Previstas (R$)', 'Saldo Projetado (R$)', 'Origem'], ';');
        foreach ($cx['projecao']['itens'] as $p) {
            fputcsv($out, [$p['data'], $brl($p['entradas']), $brl($p['saidas']), $brl($p['saldo_projetado']), $p['detalhes']], ';');
        }
    } elseif ($tipo === 'obras') {
        $ob = $service->getObras(
            $filters['data_ini'],
            $filters['data_fim'],
            $filters['incluir_arquivo'],
            (string)($_GET['posicao'] ?? ''),
            (string)($_GET['busca'] ?? '')
        );
        fputcsv($out, ['Código', 'Obra', 'Posição', 'Diagnóstico', 'Previsto (R$)', 'Faturado (R$)', 'Recebido (R$)', 'Custo MP (R$)', 'Custo MO (R$)', 'Gastos Totais (R$)', 'Lucro Caixa (R$)', 'Margem Caixa (%)', '% Medido', '% Pago'], ';');
        foreach ($ob['obras'] as $o) {
            fputcsv($out, [
                $o['codigo'], $o['obra'], $o['posicao'], $o['diagnostico'],
                $brl($o['valor_previsto']), $brl($o['total_faturado']), $brl($o['total_recebido']),
                $brl($o['custo_mp']), $brl($o['custo_mo']), $brl($o['gastos_totais']),
                $brl($o['lucro_caixa']), number_format((float)$o['margem_caixa_pct'], 1, ',', '.') . '%',
                number_format((float)$o['porc_medido'], 1, ',', '.') . '%',
                number_format((float)$o['porc_pago'], 1, ',', '.') . '%',
            ], ';');
        }
    } elseif ($tipo === 'estoque_mp') {
        $op = $service->getOperacional($filters['data_ini'], $filters['data_fim'], $filters['incluir_arquivo']);
        fputcsv($out, ['Código', 'Matéria-Prima', 'Fornecedor', 'Unid.', 'Estoque Atual', 'Estoque Mínimo', 'Déficit', 'Custo Unit. (R$)'], ';');
        foreach ($op['industria']['alertas_mp'] as $m) {
            fputcsv($out, [
                $m['codmateriaprima'], $m['descricao'], $m['fornecedor'], $m['unidade'],
                $brl($m['estoque']), $brl($m['estoqueminimo']), $brl($m['deficit']), $brl($m['custo_unit']),
            ], ';');
        }
    }

    fclose($out);
} catch (Throwable $e) {
    http_response_code(500);
    exit('Erro ao gerar exportação CSV.');
}
