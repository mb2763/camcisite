using By.QueryBuilder.Result;
using ExcelDataReader;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Reflection;

namespace ByUI.ExcelAktarimlar {
    public static class ByExcelExtentions {

        /*
         Ekcel Okumada Kullanilacak Ayarlar
       
        <label class="load-files-label">   Excel Dosyasi Seciniz.  <InputFile hidden OnChange="@LoadFiles" accept=".xls,.xlsx" /> </label>
         
         DataTable DT;
         private long maxFileSize = 1024 * 1024 * 20;
         private async void LoadFiles(InputFileChangeEventArgs e) {
             var file = e.File;
             using var memoryStream = new MemoryStream();
             await file.OpenReadStream(maxFileSize).CopyToAsync(memoryStream);
             var rs = memoryStream.OkuExcellDataTable();
             if (rs.IsError) { return; }
             DT = rs.Data;
             this.StateHasChanged();
         }
        */
        public static IDataResult<DataTable> OkuExcellDataTable(this MemoryStream ExcelStream) {
            if (ExcelStream == null)
                return new ErrorDataResult<DataTable>("Veri Okunamadı.");
            try {
                using (var stream = ExcelStream) {
                  
                    using (var reader = ExcelReaderFactory.CreateReader(stream)) {
                        var result = reader.AsDataSet(new ExcelDataSetConfiguration() { ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true } });
                        DataTable dtb = new DataTable();
                        dtb = result.Tables[0];
                        return new SuccessDataResult<DataTable>(dtb);
                    }
                }
            } catch (Exception e) {
                return new ErrorDataResult<DataTable>(e.ToString());

            }

        }
        public static IDataResult<List<T>> OkuExcellClass<T>(this MemoryStream ExcelStream) where T : new() {
            if (ExcelStream == null)
                return new ErrorDataResult<List<T>>("Veri Okunamadı.");
            try {
                using (var stream = ExcelStream) {
                    using (var reader = ExcelReaderFactory.CreateReader(stream)) {

                        var result = reader.AsDataSet(new ExcelDataSetConfiguration() { ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true } });
                        DataTable dtb = new DataTable();
                        dtb = result.Tables[0];
                        var x = dtb.ToClassList<T>();
                        return new SuccessDataResult<List<T>>(x); 
                    }
                }
            } catch (Exception e) {
                return new ErrorDataResult<List<T>>(e.ToString());

            }
        }


        public static List<T> ToClassList<T>(this DataTable table) where T : new() {
            List<T> data = new List<T>();
            foreach (DataRow row in table.Rows) {
                T item = GetRoww<T>(row);
                data.Add(item);
            }
            return data;
        }
        private static T GetRoww<T>(DataRow dr) {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns) {
                string sutunAdi = column.ColumnName.Replace(" ", "").Replace("-", "").Replace(".", "");
                string sutunAdiOrj = column.ColumnName;
                foreach (PropertyInfo pro in temp.GetProperties()) {
                    if (pro.Name == sutunAdi)
                        try {
                            pro.SetValue(obj, Convert.ChangeType(dr[sutunAdiOrj], pro.PropertyType), null);
                        } catch {
                            pro.SetValue(obj, null, null);
                        }
                    // pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }

        public static string GetClassTableName<T>(this T cls) where T : class {
            var don = "";
            var type = cls.GetType();
            don = type.Name;
            var tableattr = type.GetCustomAttributes(true).SingleOrDefault(attr => attr.GetType().Name == typeof(TableAttribute).Name) as dynamic;
            // if (Object.ReferenceEquals(null, tableattr))
            if (tableattr == null)
                don = type.Name;
            else
                don = tableattr.Name;
            return don;

        }
        /// <summary>
        /// clastaki IgnoreAttribute haric bütün propertyleri gosterir 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cls"></param>
        /// <returns></returns>
        public static IEnumerable<string> GetClassColumnsName<T>(this T cls) where T : class {
            var entityType = cls.GetType();
            var props = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(pi => !pi.GetCustomAttributes<NotMappedAttribute>(true).Any()
                );
            return props.Select(p => p.Name);
        }
        public static IEnumerable<string> GetClassColumnsNameAll<T>(this T cls) where T : class {
            var entityType = cls.GetType();
            var props = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            return props.Select(p => p.Name);
        }

        public static T DeserializeFromJsonObject<T>(this string @this) where T : class {
            return JsonConvert.DeserializeObject<T>(@this);
        }
         
        public static string SerializeFromJsonString<T>(this T itm) where T : class {
            return JsonConvert.SerializeObject(itm, Formatting.Indented);
        }

        

        //public static DataTable ToDataTable<T>(this IEnumerable<T> list, string adi) where T : class {
        //    Type type = typeof(T);
        //    //  string name = type.AlClassTableName();
        //    var properties = type.GetProperties();
        //    DataTable dataTable = new DataTable();
        //    foreach (PropertyInfo info in properties) {
        //        dataTable.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
        //    }
        //    foreach (T entity in list) {
        //        object[] values = new object[properties.Length];
        //        for (int i = 0; i < properties.Length; i++) {
        //            values[i] = properties[i].GetValue(entity);
        //        }
        //        dataTable.Rows.Add(values);
        //    }
        //    dataTable.TableName = adi;
        //    return dataTable;
        //}
        //public static DataTable ToDataTable<T>(this List<T> list, string adi) where T : class {
        //    Type type = typeof(T);
        //    //  string name = type.AlClassTableName();
        //    var properties = type.GetProperties();
        //    DataTable dataTable = new DataTable();
        //    foreach (PropertyInfo info in properties) {
        //        dataTable.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
        //    }
        //    foreach (T entity in list) {
        //        object[] values = new object[properties.Length];
        //        for (int i = 0; i < properties.Length; i++) {
        //            values[i] = properties[i].GetValue(entity);
        //        }
        //        dataTable.Rows.Add(values);
        //    }
        //    dataTable.TableName = adi;
        //    return dataTable;
        //}
        //public static DataTable ToDataTable<T>(this T entity, string adi) where T : class {
        //    Type type = typeof(T);
        //    //  string name = type.AlClassTableName();
        //    var properties = type.GetProperties();
        //    DataTable dataTable = new DataTable();
        //    foreach (PropertyInfo info in properties) {
        //        dataTable.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
        //    }
        //    object[] values = new object[properties.Length];
        //    for (int i = 0; i < properties.Length; i++) {
        //        values[i] = properties[i].GetValue(entity);
        //    }
        //    dataTable.Rows.Add(values);
        //    dataTable.TableName = adi;
        //    return dataTable;
        //}
    }
}
