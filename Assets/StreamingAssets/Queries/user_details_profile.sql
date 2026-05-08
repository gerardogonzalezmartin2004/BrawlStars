SELECT
    u.user_id,
    u.nickname,
    t.total_trophies,
    r.rank_id,
    r.name AS rank_name
FROM users u
JOIN (
    SELECT SUM(trophies) AS total_trophies
    FROM user_brawlers
    WHERE user_id = @userId
) AS t ON 1 = 1
LEFT JOIN ranks r
    ON t.total_trophies BETWEEN r.min_trophies AND r.max_trophies
WHERE u.user_id = @userId;
 