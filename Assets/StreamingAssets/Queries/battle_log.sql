SELECT
    mu.match_id,
    mt.name                              AS match_type_name,
    mt.modality,
    mu.result,
    TO_DAYS(CURRENT_DATE()) - TO_DAYS(m.date) AS days_ago
FROM match_user mu
JOIN matches     m  ON m.match_id       = mu.match_id
JOIN match_types mt ON mt.match_type_id = m.match_type_id
WHERE mu.user_id = @userId
ORDER BY m.date DESC
LIMIT 20;
