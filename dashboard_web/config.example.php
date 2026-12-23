<?php
/**
 * Tecnocril Indústria e Comércio de Tintas — Configuração do Dashboard Online
 *
 * INSTRUÇÕES PARA KINGHOST (Revenda / Subpasta /dashboard):
 * 1. Copie este arquivo para `config.php` na mesma pasta (`www/dashboard/config.php`).
 * 2. Preencha os dados do banco MySQL criados no Painel KingHost
 *    (ex.: host `mysql.tecnocrilonline.com.br`, banco `tecnocril`).
 * 3. NUNCA envie `config.php` para repositórios públicos (já está bloqueado no .htaccess e .gitignore).
 */

declare(strict_types=1);

return [
    'app' => [
        'name' => 'Tecnocril — Painel Gerencial',
        'subtitle' => 'Diretoria & Gerência Financeira',
        'timezone' => 'America/Sao_Paulo',
        // URL de retorno ao site principal (relativa à subpasta /dashboard/)
        'site_url' => '../',
        // Tempo de inatividade da sessão em segundos (30 minutos)
        'session_timeout' => 1800,
        // Máximo de tentativas falhas de login na sessão (mesma regra do FrmLogin.cs)
        'max_login_attempts' => 3,
        // Tempo de bloqueio temporário após atingir o limite de tentativas (segundos)
        'lockout_seconds' => 300,
        // Exibir erros detalhados apenas em ambiente local de desenvolvimento
        'debug' => false,
    ],

    'db' => [
        'host' => 'mysql.tecnocrilonline.com.br', // Confirme o host exato no Painel KingHost
        'port' => 3306,
        'database' => 'SEU_BANCO_MYSQL',          // Nome do banco criado no Painel KingHost
        'username' => 'SEU_USUARIO_MYSQL',
        'password' => 'SUA_SENHA_MYSQL',
        'charset' => 'utf8mb4',
        // Informe o caminho do certificado CA caso deseje forçar SSL no MySQL
        'ssl_ca' => null,
    ],
];
