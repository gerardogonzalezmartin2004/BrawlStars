SELECT
    u.nickname,
    SUM(ub.trophies) AS total_trophies,
    u.bling,
    u.coins,
    u.gems
FROM users u
LEFT JOIN user_brawlers ub ON ub.user_id = u.user_id
WHERE u.user_id = @userId
GROUP BY u.user_id, u.nickname, u.bling, u.coins, u.gems;