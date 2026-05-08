SELECT
    (SELECT COUNT(*) FROM user_brawlers WHERE user_id = @userId) AS unlocked_count,
    (SELECT COUNT(*) FROM brawlers)                              AS total_count;
