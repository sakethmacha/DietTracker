using System;
using System.Data;
using System.Data.SqlClient;

namespace DietTracker
{
    public static class DashboardRepository
    {
        public static DataTable GetDailyEntries(int userId, DateTime date)
        {
            var table = new DataTable();
            using (var con = Db.Open())
            using (var cmd = new SqlCommand(@"
                SELECT me.MealType, fi.FoodName, fe.QuantityInGrams, fe.Calories, fe.Protein, fe.Carbs, fe.Fat
                FROM dbo.MealEntries me
                INNER JOIN dbo.FoodEntries fe ON fe.MealEntryId=me.MealEntryId
                INNER JOIN dbo.FoodItems fi ON fi.FoodId=fe.FoodId
                WHERE me.UserId=@UserId AND me.MealDate=@Date
                ORDER BY CASE me.MealType WHEN 'Breakfast' THEN 1 WHEN 'Lunch' THEN 2 WHEN 'Snacks' THEN 3 ELSE 4 END, fe.EntryId", con))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;
                using (var da = new SqlDataAdapter(cmd)) da.Fill(table);
            }
            return table;
        }

        public static DataTable GetMealTotals(int userId, DateTime date)
        {
            var table = new DataTable();
            using (var con = Db.Open())
            using (var cmd = new SqlCommand(@"
                SELECT me.MealType,
                       SUM(fe.Calories) AS Calories,
                       SUM(fe.Protein) AS Protein,
                       SUM(fe.Carbs) AS Carbs,
                       SUM(fe.Fat) AS Fat
                FROM dbo.MealEntries me
                INNER JOIN dbo.FoodEntries fe ON fe.MealEntryId=me.MealEntryId
                WHERE me.UserId=@UserId AND me.MealDate=@Date
                GROUP BY me.MealType
                ORDER BY CASE me.MealType WHEN 'Breakfast' THEN 1 WHEN 'Lunch' THEN 2 WHEN 'Snacks' THEN 3 ELSE 4 END", con))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;
                using (var da = new SqlDataAdapter(cmd)) da.Fill(table);
            }
            return table;
        }
    }
}
