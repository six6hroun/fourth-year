import java.awt.Font;
import java.nio.file.Files;
import java.nio.file.Path;
import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;
import javax.swing.*;
import org.apache.jena.query.*;
import org.apache.jena.rdf.model.*;

/** Видимые результаты фактического запуска Jena для отчётов. */
public class SportEvidence {
    public static void main(String[] args) throws Exception {
        Path root = Path.of(args.length == 0 ? "." : args[0]);
        Path ontology = root.resolve("Спорт_ЛР7.ttl");
        Model model = ModelFactory.createDefaultModel();
        try (var input = Files.newInputStream(ontology)) {
            model.read(input, null, "TURTLE");
        }
        var tabs = new JTabbedPane();
        var sections = Files.readString(root.resolve("sport_lab6_queries.rq")).split("(?m)^# \\d+\\. ");
        for (int i = 1; i < sections.length; i++) {
            String[] part = sections[i].split("\n", 2);
            String queryText = sections[0].strip() + "\n\n" + part[1].strip();
            var query = QueryFactory.create(queryText);
            var output = new ByteArrayOutputStream();
            try (var stream = new PrintStream(output, true, StandardCharsets.UTF_8);
                 var execution = QueryExecution.create(query, model)) {
                ResultSetFormatter.out(stream, execution.execSelect(), query);
            }
            add(tabs, "Запрос №" + i, part[0] + "\n\n" + queryText + "\n\n" +
                output.toString(StandardCharsets.UTF_8));
        }
        var output = new ByteArrayOutputStream();
        var console = System.out;
        try (var stream = new PrintStream(output, true, StandardCharsets.UTF_8)) {
            System.setOut(stream);
            SportJena.main(new String[] { ontology.toString() });
        } finally {
            System.setOut(console);
        }
        add(tabs, "Консоль Jena", "SportJena.main — Apache Jena 4.10.0\nВход: Спорт_ЛР7.ttl\n\n" +
            output.toString(StandardCharsets.UTF_8));
        model.close();
        var frame = new JFrame("Спорт — результаты Apache Jena");
        frame.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        frame.add(tabs);
        frame.setSize(960, 610);
        frame.setLocationRelativeTo(null);
        frame.setVisible(true);
    }

    private static void add(JTabbedPane tabs, String title, String value) {
        var area = new JTextArea(value);
        area.setEditable(false);
        area.setFont(new Font(Font.MONOSPACED, Font.PLAIN, 16));
        area.setCaretPosition(0);
        tabs.addTab(title, new JScrollPane(area));
    }
}
