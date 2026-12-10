<?php

header('Content-Type: application/json');

echo file_get_contents(
    __DIR__ . '/changelog.json'
);

exit;