SELECT COUNT(*) AS win_streak
FROM match_user mu
JOIN matches m ON m.match_id = mu.match_id
JOIN (
    SELECT MAX(m2.date) AS ultima_derrota
    FROM match_user mu2
    JOIN matches m2 ON m2.match_id = mu2.match_id
    WHERE mu2.user_id = @userId
      AND mu2.result != 'Victoria'
) AS t ON m.date > t.ultima_derrota OR t.ultima_derrota IS NULL
WHERE mu.user_id = @userId
  AND mu.result  = 'Victoria';
 