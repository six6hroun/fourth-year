import java.io.InputStream;
import java.nio.file.Files;
import java.nio.file.Path;
import org.apache.jena.rdf.model.Model;
import org.apache.jena.rdf.model.ModelFactory;
import org.apache.jena.rdf.model.StmtIterator;
import org.apache.jena.query.QueryExecution;
import org.apache.jena.query.QueryFactory;
import org.apache.jena.query.ResultSetFormatter;

/** Чтение спортивной онтологии и выборка данных средствами Apache Jena. */
public class SportJena {
    private static final String NS = "http://www.semanticweb.org/anna/ontologies/2026/9/untitled-ontology-16/";
    public static void main(String[] args) throws Exception {
        Path path = Path.of(args.length == 0 ? "Спорт_ЛР7.ttl" : args[0]);
        Model model = ModelFactory.createDefaultModel();
        try (InputStream input = Files.newInputStream(path)) {
            model.read(input, null, "TURTLE");
        }
        System.out.println("Число RDF-троек: " + model.size());
        System.out.println("Свойства индивида Спорт_Общий:");
        StmtIterator iter = model.getResource(NS + "Спорт_Общий").listProperties();
        try {
            while (iter.hasNext()) {
                var s = iter.nextStatement();
                System.out.printf("%s → %s%n", s.getPredicate().getLocalName(),
                    s.getObject().isURIResource() ? s.getResource().getLocalName() : s.getObject());
            }
        }
        finally { iter.close(); }
        var query = QueryFactory.create("PREFIX : <" + NS + "> SELECT ?trainer WHERE { :Спорт_Общий :имеетТренера ?trainer }");
        try (QueryExecution execution = QueryExecution.create(query, model)) {
            ResultSetFormatter.out(System.out, execution.execSelect(), query);
        }
        model.close();
    }
}
