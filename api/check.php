<?php

header('Content-Type: application/json');

$config = json_decode(
    file_get_contents(__DIR__ . '/version.json'),
    true
);

$clientVersion =
    $_GET['version'] ?? '0.0.0';

echo json_encode([
    'clientVersion' => $clientVersion,
    'currentVersion' => $config['version'],
    'updateAvailable' => version_compare(
        $config['version'],
        $clientVersion,
        '>'
    ),
    'forceUpdate' => version_compare(
        $clientVersion,
        $config['minVersion'],
        '<'
    ),
    'downloadUrl' => $config['downloadUrl']
]);
exit;
