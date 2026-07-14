## API Employés – Exercice d'Entretien

Vous devez implémenter les méthodes dans `EmployeeService` et les exposer via des points de terminaison (endpoints) d'API.
Les tests unitaires fournis sont délibérément souples : ils permettent aux candidats juniors comme seniors de réussir, tout en révélant les différences de maturité en matière de conception.

---

### Question 1 – Statistiques Salariales par Département

Point de terminaison : `GET /api/employees/department-metrics`  
Exigences :

- Retourner le salaire moyen, minimum et maximum par département.
- Retourner le deuxième salaire moyen le plus élevé parmi tous les départements.
- Gérer les cas limites (liste vide, département unique).

---

### Question 2 – Salaire Total pour un Manager et ses Subordonnés

Point de terminaison : `GET /api/employees/{name}/total-salary`  
Exigences :

- Pour un manager donné, calculer son salaire ainsi que celui de tous les membres directs et indirects de son équipe.
- Gérer les cas limites (manager nul, aucun membre dans l'équipe).

---

### Question 3 – Manager avec la plus Grande Hiérarchie

Point de terminaison : `GET /api/employees/highest-hierarchy`  
Exigences :

- Pour chaque manager, calculer le nombre total de subordonnés directs et indirects.
- Retourner le manager ayant la hiérarchie la plus importante.
- Gérer les cas limites (aucun employé, égalités).