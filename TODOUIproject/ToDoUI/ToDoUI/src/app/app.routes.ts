import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';


@Component({
selector: 'app-unique-form',
templateUrl: './unique-form.component.html',
styleUrls: ['./unique-form.component.scss']
})
export class AppComponent implements OnInit {
form!: FormGroup;
categories = ['Electronics', 'Groceries', 'Clothing', 'Personal Care', 'Home Appliances', 'Dairy Products'];
statusOptions = ['Active', 'Inactive'];


constructor(private fb: FormBuilder) {}


ngOnInit(): void {
this.form = this.fb.group({
itemName: ['', [Validators.required, Validators.minLength(2)]],
category: [this.categories[0], Validators.required],
description: ['', Validators.maxLength(250)],
price: [null, [Validators.required, Validators.min(0)]],
quantity: [1, [Validators.required, Validators.min(0)]],
status: ['Active'],
search: ['']
});
}


submit() {
if (this.form.invalid) {
this.form.markAllAsTouched();
return;
}
console.log('Form submitted', this.form.value);
alert('Saved — check console for payload.');
}


resetForm() {
this.form.reset({ category: this.categories[0], status: 'Active', quantity: 1 });
}


// small helper for friendly validation messages
get fm() { return this.form.controls; }
}
