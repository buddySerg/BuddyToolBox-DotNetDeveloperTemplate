<?php

header('Content-Type: application/json');

$releases = json_decode(
    file_get_contents(__DIR__ . '/changelog.json'),
    true
);

if (!$releases) {
    http_response_code(404);

    echo json_encode([
        'error' => 'No releases found'
    ]);

    exit;
}

usort($releases, function ($a, $b) {
    return version_compare(
        $b['version'],
        $a['version']
    );
});

echo json_encode(
    $releases[0],
    JSON_PRETTY_PRINT
);

exit;
