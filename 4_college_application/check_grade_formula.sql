-- Check if 'grade' is a computed column
SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.is_computed,
    cc.definition AS ComputedFormula
FROM sys.columns c
LEFT JOIN sys.computed_columns cc ON c.object_id = cc.object_id AND c.column_id = cc.column_id
LEFT JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('[college master]')
    AND c.name = 'grade';

-- Check for triggers on the table
SELECT 
    t.name AS TriggerName,
    OBJECT_DEFINITION(t.object_id) AS TriggerDefinition
FROM sys.triggers t
WHERE t.parent_id = OBJECT_ID('[college master]');

-- Check for stored procedures related to grade calculation
SELECT 
    p.name AS ProcedureName,
    OBJECT_DEFINITION(p.object_id) AS ProcedureDefinition
FROM sys.procedures p
WHERE OBJECT_DEFINITION(p.object_id) LIKE '%grade%'
    AND OBJECT_DEFINITION(p.object_id) LIKE '%college master%';
