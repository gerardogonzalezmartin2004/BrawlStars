
SELECT user_id, nickname
FROM users
WHERE user_id = @userId
LIMIT 1;
