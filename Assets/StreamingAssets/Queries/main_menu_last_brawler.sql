
SELECT   mu.brawler_id, ub.trophies,   ub.level
FROM match_user mu
JOIN matches m        ON m.match_id   = mu.match_id
JOIN user_brawlers ub ON ub.user_id   = mu.user_id
AND ub.brawler_id = mu.brawler_id
WHERE mu.user_id = @userId
ORDER BY m.date DESC
LIMIT 1;
