
SELECT   b.brawler_id, b.name  AS brawler_name,  b.description  AS brawler_description,  c.name    AS class_name, r.name   AS rarity_name, ub.trophies, ub.level, ROUND(b.health * POWER(1.1, ub.level - 1))               AS scaled_health,
    ROUND(a.damage * POWER(1.1, ub.level - 1))   AS scaled_damage, a.projectiles_per_attack,  s.name   AS super_name, t.description    AS trait_description
FROM brawlers b
JOIN classes        c  ON c.class_id   = b.class_id
JOIN rarities       r  ON r.rarity_id  = b.rarity_id
JOIN attacks        a  ON a.attack_id  = b.attack_id
JOIN supers         s  ON s.super_id   = b.super_id
LEFT JOIN traits    t  ON t.trait_id   = b.trait_id
JOIN user_brawlers  ub ON ub.brawler_id = b.brawler_id
AND ub.user_id   = @userId
WHERE b.brawler_id = @brawlerId;
