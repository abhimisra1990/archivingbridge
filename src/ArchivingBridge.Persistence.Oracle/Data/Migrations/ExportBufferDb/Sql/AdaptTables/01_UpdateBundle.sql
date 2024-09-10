DECLARE
    CURSOR c_table_data IS
        SELECT
            Identifier,
            ConfigKey,
            ProcState,
            LastChanged,
            DateCreated,
            CustomData
        FROM OLD_ABR_EXP_BUNDLE;
    
    TYPE t_tableData IS TABLE OF OLD_ABR_EXP_BUNDLE%ROWTYPE;
    tab_Data t_tableData;
BEGIN
    
    OPEN c_table_data;
        LOOP
            FETCH c_table_data BULK COLLECT
            INTO tab_Data LIMIT 10000;
            EXIT WHEN tab_Data.COUNT = 0;
            FORALL i IN 1 .. tab_Data.COUNT SAVE EXCEPTIONS
                INSERT /*+ APPEND */
            INTO ABR_EXP_BUNDLE
            VALUES tab_Data (i)

            EXCEPTION
                WHEN OTHERS THEN
                    errors := SQL%BULK_EXCEPTIONS.COUNT;
                    FOR i IN 1 .. errors LOOP
                        error_index := SQL%BULK_EXCEPTIONS(i).ERROR_INDEX;
                        DBMS_OUTPUT.PUT_LINE('Error at index ' || error_index || ': ' || SQLERRM(SQL%BULK_EXCEPTIONS(i).ERROR_CODE));
                    END LOOP;
 
                    -- Handle ORA-24381 specifically
                    IF SQLCODE = -24381 THEN
                        DBMS_OUTPUT.PUT_LINE('ORA-24381: error(s) in array DML');
                    END IF;

            COMMIT;
        END LOOP;
    CLOSE c_table_data;
END;