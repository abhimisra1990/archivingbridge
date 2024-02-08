DECLARE
    CURSOR c_table_data IS
        SELECT
            "Identifier",
            "TenantId",
            "ModuleId",
            "AdapterType",
            "ConfigData",
            "LastChanged"
        FROM ABR_CFG_SETTINGS;
    
    TYPE t_tableData IS TABLE OF ABR_CFG_SETTINGS%ROWTYPE;
    tab_Data t_tableData;
    
    table_not_exist exception;
    pragma exception_init (table_not_exist,-00942);
BEGIN
    
    OPEN c_table_data;
        LOOP
            FETCH c_table_data BULK COLLECT
            INTO tab_Data LIMIT 10000;
            EXIT WHEN tab_Data.COUNT = 0;
            FORALL i IN 1 .. tab_Data.COUNT
                INSERT /*+ APPEND */
            INTO ABR_CFG_SETTINGS
            VALUES tab_Data (i);
            COMMIT;
        END LOOP;
    CLOSE c_table_data;
EXCEPTION
    WHEN table_not_exist THEN
      dbms_output.put_line('okay');
      RETURN; -- do nothing
END;