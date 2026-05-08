SELECT
    u.user_id,
    u.nickname,
    b.brawler_id,
    ub.trophies,
    ub.level,
    mu.result
FROM match_user mu
JOIN users          u  ON u.user_id     = mu.user_id
JOIN brawlers       b  ON b.brawler_id  = mu.brawler_id
JOIN user_brawlers  ub ON ub.user_id    = mu.user_id
  AND ub.brawler_id = mu.brawler_id
WHERE mu.match_id = @matchId
ORDER BY mu.result DESC, ub.trophies DESC;