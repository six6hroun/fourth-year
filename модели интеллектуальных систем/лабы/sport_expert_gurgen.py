"""Извлечение спортивных фактов из текстов ограниченного шаблона, Python 3."""
import json
import re
import sys
from pathlib import Path
from urllib.parse import quote

NS = 'http://www.semanticweb.org/anna/ontologies/2026/9/untitled-ontology-16/'
RULES = [
    (r'тренер\s+([А-ЯЁ][а-яё]+)\s+тренирует\s+спортсмена\s+([А-ЯЁ][а-яё]+)', 'Тренер', 'тренирует', 'Спортсмен'),
    (r'спортсмен\s+([А-ЯЁ][а-яё]+)\s+тренируется\s+у\s+тренера\s+([А-ЯЁ][а-яё]+)', 'Спортсмен', 'тренируетсяУ', 'Тренер'),
    (r'спорт\s+[«"]([^»"]+)[»"]\s+использует\s+инвентарь\s+[«"]([^»"]+)[»"]', 'Спорт', 'использует', 'Инвентарь'),
]

def identifier(kind, name):
    return '<' + NS + quote(kind + '_' + re.sub(r'\s+', '_', name.strip()), safe='_') + '>'

def extract(text):
    return [(left, m.group(1), prop, right, m.group(2)) for pattern, left, prop, right in RULES for m in re.finditer(pattern, text, re.IGNORECASE)]

def main():
    root = Path(__file__).resolve().parent
    source = Path(sys.argv[1]) if len(sys.argv)>1 else root/'sport_input_gurgen.txt'
    target = Path(sys.argv[2]) if len(sys.argv)>2 else root/'sport_extracted_gurgen.ttl'
    facts = extract(source.read_text(encoding='utf-8'))
    triples = ['@prefix : <'+NS+'> .', '@prefix owl: <http://www.w3.org/2002/07/owl#> .', '@prefix rdfs: <http://www.w3.org/2000/01/rdf-schema#> .', '', '<urn:sport:extracted> a owl:Ontology .', '']
    for lt, ln, prop, rt, rn in facts:
        left, right = identifier(lt, ln), identifier(rt, rn)
        triples.extend([f'{left} a owl:NamedIndividual, :{lt} ; rdfs:label {json.dumps(ln, ensure_ascii=False)} ; :{prop} {right} .', f'{right} a owl:NamedIndividual, :{rt} ; rdfs:label {json.dumps(rn, ensure_ascii=False)} .', ''])
        print(f'{lt} «{ln}» - {prop} -> {rt} «{rn}»')
    target.write_text('\n'.join(triples), encoding='utf-8')
    print(f'Найдено связей: {len(facts)}; граф: {target}')

if __name__ == '__main__':
    main()
