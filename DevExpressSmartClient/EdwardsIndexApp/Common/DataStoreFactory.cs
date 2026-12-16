using DevExpress.Xpo.DB;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace EdwardsIndexAppCommon
{
    public static class DataStoreFactory
    {
        static bool forceCreateSchema;

        public static bool ForceCreateSchema
        {
            get
            {
                return DataStoreFactory.forceCreateSchema;
            }
            set
            {
                DataStoreFactory.forceCreateSchema = value;
            }
        }

        public static IDataStore CreateDataStore()
        {
            IDataStore dataStoreSqLite;
            forceCreateSchema = false;
            try
            {
                if (!Directory.Exists(@"C:\EdwardsIndexAppDataStoreService"))
                {
                    Directory.CreateDirectory(@"C:\EdwardsIndexAppDataStoreService");
                    forceCreateSchema = true;
                }


                dataStoreSqLite = DevExpress.Xpo.XpoDefault.GetConnectionProvider(

				// Local userprofile based location.
				//DevExpress.Xpo.DB.SQLiteConnectionProvider.GetConnectionString(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), @".\EdwardsIndexApp.db3")),
				// Server based location.
                DevExpress.Xpo.DB.SQLiteConnectionProvider.GetConnectionString(Path.Combine(@"C:\EdwardsIndexAppDataStoreService", @"EdwardsIndexApp.db3")),


                DevExpress.Xpo.DB.AutoCreateOption.DatabaseAndSchema);

            }
            catch (Exception e)
            {
                Trace.WriteLine("GetConnectionProvider could not get created: " + e.Message);
                throw;
            }

            return dataStoreSqLite;
        }
    }
}
