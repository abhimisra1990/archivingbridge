DECLARE
    CURSOR c_table_data IS
        SELECT
            "Identifier",
            "ConfigKey",
            "ContentId",
            "ContentData",
            "ContentMetaInfo",
            "ContentType",
            "ContentHash",
            "ArchivingState",
            "ArchivingDate",
            "LastChanged",
            "RetryCount",
            "LastMessage",
            "BundleId",
            "CustomData"
        FROM OLD_ABR_EXP_BUFFER;
    
    TYPE t_tableData IS TABLE OF OLD_ABR_EXP_BUFFER%ROWTYPE;
    tab_Data t_tableData;
BEGIN
    
    OPEN c_table_data;
        LOOP
            FETCH c_table_data BULK COLLECT
            INTO tab_Data LIMIT 10000;
            EXIT WHEN tab_Data.COUNT = 0;
            FORALL i IN 1 .. tab_Data.COUNT
                INSERT /*+ APPEND */
            INTO ABR_EXP_BUFFER
            VALUES tab_Data (i);
            COMMIT;
        END LOOP;
    CLOSE c_table_data;
END;
