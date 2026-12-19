using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RpgApp.Shared.Enums;
using RpgApp.Shared.Models;

namespace RpgApp.Services;

public static class BattleReportPdf
{
    public static byte[] Generate(Battle battle)
    {
        var teamA = battle.PartyA?.Name ?? "Team A";
        var teamB = battle.PartyB?.Name ?? "Team B";

        var result = battle.Outcome switch
        {
            BattleOutcome.TeamAWon => $"{teamA} won",
            BattleOutcome.TeamBWon => $"{teamB} won",
            _ => "Draw"
        };

        var rounds = battle.Rounds.OrderBy(r => r.RoundNumber).ToList();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(text => text.FontSize(10));

                page.Header().Column(column =>
                {
                    column.Item().Text("Battle report").FontSize(22).Bold();
                    column.Item().Text($"{teamA} vs {teamB}").FontSize(14);
                    column.Item().Text($"Date: {battle.Date.ToLocalTime():yyyy-MM-dd HH:mm}  ·  Seed: {battle.Seed}")
                        .FontColor(Colors.Grey.Darken1);
                });

                page.Content().PaddingVertical(15).Column(column =>
                {
                    column.Spacing(10);

                    column.Item().Background(Colors.Grey.Lighten3).Padding(10).Column(summary =>
                    {
                        summary.Item().Text($"Result: {result}").FontSize(13).Bold();
                        summary.Item()
                            .Text(
                                $"Attacks: {battle.RoundCount}   ·   Total damage: {battle.TotalDamage}   ·   Critical hits: {battle.CriticalHitCount}");
                    });

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(35);
                            columns.RelativeColumn();
                            columns.ConstantColumn(55);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCell).Text("#").Bold();
                            header.Cell().Element(HeaderCell).Text("Action").Bold();
                            header.Cell().Element(HeaderCell).AlignRight().Text("Damage").Bold();
                        });

                        foreach (var round in rounds)
                        {
                            string color = round.IsCritical ? Colors.Red.Darken2 : Colors.Black;

                            table.Cell().Element(BodyCell).Text(round.RoundNumber.ToString());
                            table.Cell().Element(BodyCell).Text(round.GetDescription()).FontColor(color);
                            table.Cell().Element(BodyCell).AlignRight().Text(round.Damage.ToString()).FontColor(color);
                        }
                    });
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    private static IContainer HeaderCell(IContainer container)
    {
        return container.BorderBottom(1).BorderColor(Colors.Grey.Darken1).PaddingVertical(4);
    }

    private static IContainer BodyCell(IContainer container)
    {
        return container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3);
    }
}