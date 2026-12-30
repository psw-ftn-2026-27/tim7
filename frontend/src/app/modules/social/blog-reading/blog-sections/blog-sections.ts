import { Component, input } from '@angular/core';
import { BlogSectionDto } from '../../api/social-api-types';

// The key points of a tour blog, in the order of the tour.
@Component({
  selector: 'app-blog-sections',
  styleUrl: './blog-sections.scss',
  templateUrl: './blog-sections.html',
})
export class BlogSections {
  readonly sections = input.required<BlogSectionDto[]>();
}
