<?php
/**
 * Tecnocril — App de Medições de Obras (API REST + PWA Mobile)
 *
 * INSTRUÇÕES DE CONFIGURAÇÃO (KingHost — ex.: www.tecnocrilonline.com.br/medicoes/):
 * 1. Copie este arquivo para `config.php` na mesma pasta.
 * 2. Preencha os dados do banco MySQL e defina uma chave `token_secret` forte.
 * 3. NUNCA envie `config.php` para o Git (já está ignorado em .gitignore e bloqueado em .htaccess).
 */

declare(strict_types=1);

return [
    'app' => [
        'name' => 'Tecnocril Medições',
        'timezone' => 'America/Sao_Paulo',
        // Chave secreta usada para assinar tokens Bearer do App Android (altere em produção!)
        'token_secret' => 'ALTERE_ESTA_CHAVE_SECRETA_TECNOCRIL_MEDICOES_2026',
        // Validade do token do App Android (em segundos — 7 dias)
        'token_ttl' => 604800,
        'max_login_attempts' => 5,
        'lockout_seconds' => 300,
        'debug' => false,
    ],

    'db' => [
        'host' => 'mysql.tecnocrilonline.com.br',
        'port' => 3306,
        'database' => 'SEU_BANCO_MYSQL',
        'username' => 'SEU_USUARIO_MYSQL',
        'password' => 'SUA_SENHA_MYSQL',
        'charset' => 'utf8mb4',
        'timeout' => 10,
        'ssl_ca' => null,
    ],
];
