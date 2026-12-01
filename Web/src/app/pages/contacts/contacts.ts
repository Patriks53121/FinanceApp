import { Component } from '@angular/core';
import { Feedback } from '../../components/feedback/feedback';

@Component({
  standalone: true,
  imports: [Feedback],
  selector: 'app-contacts',
  styleUrl: './contacts.css',
  templateUrl: './contacts.html',
})
export class Contacts {

  activeOption: number | null = null;

  openOption(option: number) {
    if(this.activeOption !== null && this.activeOption === option) {
      this.activeOption = null;
      return;
    }
    this.activeOption = option;
  }



}
