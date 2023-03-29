
CREATE TABLESPACE $$SchemaUsername$$DATA DATAFILE '$$DATAFILEPATH_1$$' 
       SIZE $$DATA_TS_INITIAL_SIZE$$ AUTOEXTEND ON NEXT $$DATA_TS_NEXT_EXTENT$$ MAXSIZE 32767M 
       LOGGING EXTENT MANAGEMENT LOCAL SEGMENT SPACE MANAGEMENT AUTO;

CREATE TABLESPACE $$SchemaUsername$$INDX DATAFILE '$$DATAFILEPATH_2$$' 
       SIZE $$INDX_TS_INITIAL_SIZE$$ AUTOEXTEND ON NEXT $$INDX_TS_NEXT_EXTENT$$ MAXSIZE 32767M 
       LOGGING EXTENT MANAGEMENT LOCAL SEGMENT SPACE MANAGEMENT AUTO;

-- create users and roles
create user $$SchemaUsername$$  identified by $$SchemaPassword$$
  default tablespace $$SchemaUsername$$DATA 
  temporary tablespace TEMP
  quota unlimited on $$SchemaUsername$$DATA  
  quota unlimited on $$SchemaUsername$$INDX;

-- grant necessary rights to user '$$SchemaUsername$$'
grant alter session to $$SchemaUsername$$;
grant create procedure to $$SchemaUsername$$;
grant create synonym to $$SchemaUsername$$;
grant create view to $$SchemaUsername$$;
grant create session to $$SchemaUsername$$;
grant create table to $$SchemaUsername$$;
grant create type to $$SchemaUsername$$;
grant create any context to $$SchemaUsername$$;
grant execute on dbms_session to $$SchemaUsername$$;


