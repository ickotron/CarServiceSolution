$(document).ready(function () { 
    

    const commentList = $('#comments-list'); 
    

    function loadComments() { 
        
        const storedComments = localStorage.getItem('comments'); 
        
        if (storedComments) { 
            
            const comments = JSON.parse(storedComments); 
            
            comments.forEach(comment => { 
                
                addCommentToList(comment); 
                
            });
        }
    }

    function saveComments() { 
        
        const comments = []; 
        
        $('#comments-list li').each(function () { 
            
            comments.push($(this).find('.comment-text').text()); 
            
        });
        localStorage.setItem('comments', JSON.stringify(comments)); 
        
    }

    function addCommentToList(comment) { 
        const listItem = `
            <li class="comment-box">
                <span class="comment-text">${comment}</span> <!-- Текст на коментара -->
            </li>
        `;
        commentList.append(listItem); 
        
        

        if ($('#comments-list li').length > 10) { 
            
            $('#comments-list li:first').remove(); 
            
        }
    }

    loadComments(); 
    

    $('#feedback-form').submit(function (event) { 
        
        event.preventDefault(); 
        
        const comment = $('#comment').val().trim(); 
        
        if (comment) { 
            
            addCommentToList(comment); 
            
            saveComments(); 
            
            $('#comment').val(''); 
            
        } else {
            alert('Моля, напишете мнение!'); 
            
        }
    });

    
});
