using BookingApp.DTO.OwnerDTO;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using System.Collections.Generic;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace BookingApp.Service.OwnerService
{
    public static class PdfReportTableService
    {
        public static void BuildTable(TableDescriptor table, List<AccommodationAverageRatingReportItemDTO> data)
        {
            DefineColumns(table);
            AddHeader(table);
            AddRows(table, data);
        }
        private static void DefineColumns(TableDescriptor table)
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(2);
                columns.RelativeColumn(2);
                columns.RelativeColumn(1);
                columns.RelativeColumn(1);
                columns.RelativeColumn(1);
                columns.RelativeColumn(1);
            });
        }
        private static void AddHeader(TableDescriptor table)
        {
            string[] headers = { "Naziv smeštaja", "Lokacija", "Tip", "Čistoća", "Ponašanje", "Broj ocena" };
            table.Header(header =>
            {
                var headerColor = Colors.Blue.Lighten4; 
                foreach (var h in headers)
                    header.Cell()
                          .Background(headerColor) 
                          .Border(0.7f)
                          .Padding(5)
                          .AlignCenter()
                          .AlignMiddle()
                          .Text(h)
                          .SemiBold();
            });
        }
        private static void AddRows(TableDescriptor table, List<AccommodationAverageRatingReportItemDTO> data)
        {
            bool isEven = false;
            float rowHeight = 30f;
            foreach (var item in data)
            {
                var bgColor = isEven ? Colors.Grey.Lighten3 : Colors.White; 
                AddRow(table, item, bgColor, rowHeight);
                isEven = !isEven;
            }
        }
        private static void AddRow(TableDescriptor table, AccommodationAverageRatingReportItemDTO item, Color bgColor, float rowHeight)
        {
            table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight).Padding(5).AlignCenter().AlignMiddle().Text(item.AccommodationName).WrapAnywhere();
            table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight).Padding(5).AlignCenter().AlignMiddle().Text(item.Location).WrapAnywhere();
            table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight).Padding(5).AlignCenter().AlignMiddle().Text(item.Type).WrapAnywhere();
            table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight).Padding(5).AlignCenter().AlignMiddle().Text(item.AvgCleanliness.ToString("F1")).WrapAnywhere();
            table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight).Padding(5).AlignCenter().AlignMiddle().Text(item.AvgOwnerBehavior.ToString("F1")).WrapAnywhere();
            table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight).Padding(5).AlignCenter().AlignMiddle().Text(item.RatingsCount.ToString()).WrapAnywhere();
        }
    }
}
