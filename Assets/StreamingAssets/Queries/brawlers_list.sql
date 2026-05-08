
SELECT    b.brawler_id, b.name, ub.trophies, ub.level
FROM user_brawlers ub
JOIN brawlers b ON b.brawler_id = ub.brawler_id
WHERE ub.user_id = @userId
ORDER BY ub.trophies DESC;
