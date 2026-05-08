SELECT
    (
        SELECT b.name
        FROM match_user mu2
        JOIN brawlers b ON b.brawler_id = mu2.brawler_id
        WHERE mu2.user_id = @userId
        GROUP BY mu2.brawler_id, b.name
        ORDER BY COUNT(*) DESC
        LIMIT 1
    ) AS favorite_brawler,
    (
        SELECT b.name
        FROM match_user mu_w
        JOIN brawlers b ON b.brawler_id = mu_w.brawler_id
        JOIN (
            SELECT brawler_id, COUNT(*) AS total_matches
            FROM match_user
            WHERE user_id = @userId
            GROUP BY brawler_id
        ) AS totals ON totals.brawler_id = mu_w.brawler_id
        WHERE mu_w.user_id = @userId
          AND mu_w.result  = 'Victoria'
        GROUP BY mu_w.brawler_id, b.name, totals.total_matches
        ORDER BY COUNT(*) / totals.total_matches DESC
        LIMIT 1
    ) AS best_win_rate_brawler,
    (
        SELECT mt.name
        FROM match_user mu4
        JOIN matches     m  ON m.match_id      = mu4.match_id
        JOIN match_types mt ON mt.match_type_id = m.match_type_id
        WHERE mu4.user_id = @userId
        GROUP BY m.match_type_id, mt.name
        ORDER BY COUNT(*) DESC
        LIMIT 1
    ) AS favorite_mode;
 