using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Windows.Forms;

namespace HouseChoresManagement.Complaints
{
    [DataContract]
    public class SerializationComplaint
    {
        [DataMember]
        private List<Complaint> allComplaints;

        public SerializationComplaint()
        {
            allComplaints = new List<Complaint>();
            LoadData();
        }

        public void AddComplaint(Complaint com)
        {
            allComplaints.Add(com);
            SaveData();
        }
        public Complaint[] GetAvailableComplaints()
        {
            return allComplaints.ToArray();
        }

        public void SaveData()
        {
            //If you wish to use a different file for complaints, then you must update the filepath
            string projectDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
            string filePath = Path.Combine(projectDirectory, "Complaints/SavedComplaints.bak");

            FileStream fs = null;

            try
            {
                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                DataContractSerializer dcs = new DataContractSerializer(typeof(List<Complaint>));
                dcs.WriteObject(fs, allComplaints);

                MessageBox.Show("HouseChoresManagement data saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}");
            }
            finally
            {
                if (fs != null) fs.Close();
            }
        }

        public void LoadData()
        {
            string projectDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
            string filePath = Path.Combine(projectDirectory, "Complaints/SavedComplaints.bak");

            FileStream fs = null;

            try
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                DataContractSerializer dcs = new DataContractSerializer(typeof(List<Complaint>));
                allComplaints = (List<Complaint>)dcs.ReadObject(fs);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading file: {ex.Message}.");


            }
            finally
            {
                if (fs != null) fs.Close();
            }
        }
    }
}
