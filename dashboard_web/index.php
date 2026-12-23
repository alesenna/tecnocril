<?php
/**
 * Ponto de entrada da subpasta (http://www.tecnocrilonline.com.br/dashboard/)
 * Redireciona automaticamente para o painel autenticado ou para a tela de login.
 */

declare(strict_types=1);

require_once __DIR__ . '/app/bootstrap.php';

if (Auth::check()) {
    header('Location: dashboard.php');
    exit;
}

header('Location: login.php');
exit;
