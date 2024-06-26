create or replace PROCEDURE DeleteDataSetsFromTables_BuildAzure AS

  s_query  VARCHAR2(2000);
  n_Destroy_Active NUMBER(1);
  CURSOR curUserTables IS
    SELECT table_name
      FROM user_tables
     WHERE table_name IN ('UNIQUEPARTS',
                          'LOCATION_RESULTS',
                          'RESULTS',
                          'ERRORS',
                          'ERRORLOG',
                          'TIMELOG',
                          'JSON_RESULTS',
                          'PACKAGING_RESULTS',
                          'BATCH',
                          'BATCH_INFO',
                          'ADDITIONAL_DATA',
                          'PACKAGE_INFORMATION',
                          'SETUPS',
                          'BLOCKS',
                          'SESSION_RESULTS',
                          'PARTS',
                          'SETUP_UNIQUEPARTS',
                          'PARTS_PACKAGING_HISTORY',
                          'COMPONENTS',
                          'BOARDS',
                          'REFERENCES',
                          'BOARDRESULTS',
                          'TRANSFER_MSG_QUEUE',
                          'DISPATCH');

BEGIN

BEGIN
    SELECT nvl(LOGGING_ACTIVE, 0)
      INTO n_Destroy_Active
      FROM LOGCONFIG
     WHERE LOGCONFIG.OWNER = SYS_CONTEXT('USERENV', 'SESSION_USER')
       AND LOGCONFIG.PROCEDURE_NAME = 'PROC_DELETEDATASETSFROMTABLES_BUILDAZURE';

  EXCEPTION
    WHEN NO_DATA_FOUND THEN
      RAISE;

  END;

  IF (n_Destroy_Active = 1) THEN

      FOR r_curUserTables IN curUserTables LOOP

        s_query := 'DELETE FROM ' || r_curUserTables.Table_Name;

        IF r_curUserTables.Table_Name <> 'DISPATCH' THEN
          EXECUTE IMMEDIATE s_query;

        ELSIF r_curUserTables.Table_Name = 'DISPATCH' THEN
          DELETE FROM DISPATCH WHERE what = 'XML_ARCHIVE';
        END IF;

        dbms_output.put_line('Deleted datasets from table: ' ||
                               r_curUserTables.table_name || ';');

      END LOOP;
      COMMIT;
    END IF;
END;