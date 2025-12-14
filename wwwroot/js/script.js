function allowDrop(event) {
    event.preventDefault();
}

function drag(event) {
    event.dataTransfer.setData("text/plain", event.target.id);
}

function drop(event, newStatus) {
    event.preventDefault();
    const data = event.dataTransfer.getData("text/plain");
    const draggedElement = document.getElementById(data);

    if (draggedElement) {
        // Déplacer visuellement
        event.target.querySelector('.task-container').appendChild(draggedElement);

        // Convertir en majuscules pour matcher l'enum
        let statusEnum;
        switch (newStatus) {
            case 'todo': statusEnum = 'TODO'; break;
            case 'doing': statusEnum = 'DOING'; break;
            case 'done': statusEnum = 'DONE'; break;   // <-- ici
        }

        // Mettre à jour la session côté serveur
        fetch('/Todos/UpdateStatus', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: `libelle=${encodeURIComponent(data)}&statut=${newStatus}`
        });
    }
}
