const uri = '/Jewellery';
let Jewelleries = [];

function getItems() {
    fetch(uri)
        .then(response => response.json())
        .then(data => displayItems(data))
        .catch(error => console.error('Unable to get items.', error));
        
}

function addItem() {
    const addNameTextbox = document.getElementById('add-name');

    const item = {
        name: addNameTextbox.value.trim(),
        type: '',
        price: 0,
        category: ''

    };

    fetch(uri, {
        method: 'POST',
        headers: {
            'Accept': 'application/json',
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(item)
    })
        .then(response => response.json())
        .then(() => {
            getItems();
            addNameTextbox.value = '';
        })
        .catch(error => console.error('Unable to add item.', error));
}

function deleteItem(id) {
    fetch(`${uri}/${id}`, {
        method: 'DELETE'
    })
        .then(() => getItems())
        .catch(error => console.error('Unable to delete item.', error));
}

function displayEditForm(id) {
    const item = Jewelleries.find(item => item.id === id);
    console.log(Jewelleries);
    document.getElementById('edit-id').value = item.id;
    document.getElementById('edit-Name').value = item.name;
    document.getElementById('edit-Type').value = item.type;
    document.getElementById('edit-Price').value = item.price;
    document.getElementById('edit-Category').value = item.Category;
    document.getElementById('editForm').style.display = 'block';
}

function updateItem() {
    const itemId = document.getElementById('edit-id').value.trim();
    console.log("hgfhgf" + itemId);
    const item = {
        id: parseInt(itemId, 10),
        name: document.getElementById('edit-Name').value.trim(),
        Type: document.getElementById('edit-Type').value.trim(),
        Price: document.getElementById('edit-Price').value.trim(),
        Category: document.getElementById('edit-Category').value.trim()

    };
    console.log(item);



    fetch(`${uri}/${itemId}`, {
        method: 'PUT',
        headers: {
            'Accept': 'application/json',
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(item)
    })
        .then(() => getItems())
        .catch(error => console.error('Unable to update item.', error));

    closeInput();

    return false;
}

function closeInput() {
    document.getElementById('editForm').style.display = 'none';
}

function displayCount(itemCount) {
    const name = (itemCount === 1) ? 'Jewellery' : 'Jewellery kinds';

    document.getElementById('counter').innerText = `${itemCount} ${name}`;
}

function displayItems(data) {
    const tBody = document.getElementById('Jewelries');
    tBody.innerHTML = '';

    displayCount(data.length);

    const button = document.createElement('button');

    data.forEach(item => {
        let editButton = button.cloneNode(false);
        console.log("item gfryhgrhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhh   " + item);

        console.log("itemid     " + item.id);

        editButton.innerText = 'Edit';
        editButton.setAttribute('onclick', `displayEditForm(${item.id})`);

        let deleteButton = button.cloneNode(false);
        deleteButton.innerText = 'Delete';
        deleteButton.setAttribute('onclick', `deleteItem(${item.id})`);

        let tr = tBody.insertRow();

        let td1 = tr.insertCell(0);
        let textNode = document.createTextNode(item.name);
        td1.appendChild(textNode);

        let td2 = tr.insertCell(1);
        let textNode2 = document.createTextNode(item.type);
        td2.appendChild(textNode2);

        let td3 = tr.insertCell(2);
        let textNode3 = document.createTextNode(item.price);
        td3.appendChild(textNode3); let td4 = tr.insertCell(3);
        let textNode4 = document.createTextNode(item.category);
        td4.appendChild(textNode4);

        let td5 = tr.insertCell(4);
        td5.appendChild(editButton);
        let td6 = tr.insertCell(5);
        td6.appendChild(deleteButton);
    });

    Jewelleries = data;
}