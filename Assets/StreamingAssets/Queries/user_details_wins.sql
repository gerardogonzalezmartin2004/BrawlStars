SELECT
    (
        SELECT COUNT(*)
        FROM match_user mu
        JOIN matches m      ON m.match_id       = mu.match_id
        JOIN match_types mt ON mt.match_type_id  = m.match_type_id
        WHERE mu.user_id    = @userId
          AND mt.modality   = 'Arena de supervivencia'
          AND mu.result     = 'Victoria'
    ) AS survival_wins,
    (
        SELECT COUNT(*)
        FROM match_user mu
        JOIN matches m      ON m.match_id       = mu.match_id
        JOIN match_types mt ON mt.match_type_id  = m.match_type_id
        WHERE mu.user_id    = @userId
          AND mt.modality   = '3 contra 3'
          AND mu.result     = 'Victoria'
    ) AS team_3v3_wins;
 