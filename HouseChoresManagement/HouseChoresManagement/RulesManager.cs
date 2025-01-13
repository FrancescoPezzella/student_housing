namespace HouseChoresManagement
{
    public class RulesManager
    {
        private List<string> rulesCollection = new List<string>();
        private int ruleCounter;

        public void AddRule(string newRuleDescriprion)
        {
            rulesCollection.Add(newRuleDescriprion);
            SaveToCSV();
        }

        public void DeleteRule(int ruleIndex)
        {
            rulesCollection.RemoveAt(ruleIndex);
            SaveToCSV();
        }

        public List<string> GetRulesFromCSV()
        {
            rulesCollection.Clear();

            string filePath = "rules.csv";
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                rulesCollection.Add(line.Trim());
            }
            return rulesCollection;
        }


        private void SaveToCSV()
        {
            string filePath = "rules.csv";
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (string rule in rulesCollection)
                {
                    writer.WriteLine(rule);
                }
                writer.Flush();
            }
        }
    }
}

