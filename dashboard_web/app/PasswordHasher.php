<?php
/**
 * Hash e verificação de senhas 100% compatíveis com Tecnocril.Services.Security.PasswordHasher (.NET 4.8).
 *
 * Formato armazenado em `sys_usuarios.senha`:
 *   PBKDF2$<iteracoes>$<saltBase64>$<hashBase64>
 *
 * Algoritmo: PBKDF2-HMAC-SHA256 | Salt: 16 bytes | Hash: 32 bytes | Iterações padrão: 100000
 * Também suporta upgrade transparente de senhas legadas migradas do Paradox (mesma regra do FrmLogin.cs).
 */

declare(strict_types=1);

final class PasswordHasher
{
    private const PREFIX = 'PBKDF2';
    private const SALT_SIZE = 16;
    private const HASH_SIZE = 32;
    private const ITERATIONS = 100000;

    public static function hash(string $password): string
    {
        if ($password === '') {
            throw new InvalidArgumentException('A senha não pode ser vazia.');
        }

        $salt = random_bytes(self::SALT_SIZE);
        $derived = hash_pbkdf2('sha256', $password, $salt, self::ITERATIONS, self::HASH_SIZE, true);

        return sprintf(
            '%s$%d$%s$%s',
            self::PREFIX,
            self::ITERATIONS,
            base64_encode($salt),
            base64_encode($derived)
        );
    }

    public static function isHashed(?string $storedPassword): bool
    {
        return $storedPassword !== null && strpos(trim($storedPassword), self::PREFIX . '$') === 0;
    }

    public static function verify(string $password, ?string $storedPassword, bool &$needsRehash = false): bool
    {
        $needsRehash = false;
        if ($password === '' || $storedPassword === null || $storedPassword === '') {
            return false;
        }

        $trimmed = trim($storedPassword);
        if (strpos($trimmed, self::PREFIX . '$') !== 0) {
            // Compatibilidade com senhas legadas do Paradox ainda não convertidas
            $match = hash_equals($storedPassword, $password);
            $needsRehash = $match;
            return $match;
        }

        $parts = explode('$', $trimmed);
        if (count($parts) !== 4 || $parts[0] !== self::PREFIX) {
            return false;
        }

        $iterations = filter_var($parts[1], FILTER_VALIDATE_INT);
        if ($iterations === false || $iterations <= 0 || $iterations > 1000000) {
            return false;
        }

        $salt = base64_decode($parts[2], true);
        $expectedHash = base64_decode($parts[3], true);
        if ($salt === false || $expectedHash === false || $expectedHash === '') {
            return false;
        }

        $actualHash = hash_pbkdf2('sha256', $password, $salt, $iterations, strlen($expectedHash), true);
        return hash_equals($expectedHash, $actualHash);
    }
}
