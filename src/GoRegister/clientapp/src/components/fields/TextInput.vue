<template>
  <InputWrapper :context="context">
    <input
                :type="inputType"
                :name="context.id"
                v-model.lazy="proxy"
                :class="ifInvalidClass"
                :readonly="readonly"
                :id="context.id"
                :placeholder="placeholder"
                class="form-control"
                 v-if="!DisplayCurrency(context.dataTag)"
              />
    <table v-if="DisplayCurrency(context.dataTag)">
      <tr>
        <td>
          <input
                :type="inputType"
                v-model="amt"
                :class="ifInvalidClass"
                :readonly="readonly"
                :placeholder="placeholder"
                class="form-control"
                 @keyup="handleChange"
              />
        </td>
        <td > 
          <select class="form-control" v-model="selectedcurrency" :disabled="readonly" 
          @change="handleChange(context)" v-if="DisplayCurrency(context.dataTag)" >
             <option v-for="curr in currency" :key="curr.name" :value="curr.id+'/'+curr.name">
        {{ curr.name }}
      </option>
                </select>
        </td>
         <td style="display: none;">
        <div class="input-group">
         <div class="input-group-prepend">
    <span class="input-group-text" id="basic-addon1">$</span>
  </div>
        <input
                type="text"
                :name="context.id"
                v-model.lazy="proxy"
                :class="ifInvalidClass"
                readonly
                :id="context.id"
                :placeholder="placeholder"
                class="form-control"
              />
              </div>
        </td>
      </tr>
     
    </table>
   
     
  </InputWrapper>
</template>

<script>
import context from "../context";
import inputMixin from "../InputMixin";
import InputWrapper from "./InputWrapper.vue";

export default {
  mixins: [inputMixin],
  components: { InputWrapper },
  props: {
    value: {
      type: String,
      default: ""
    },
    rates:[],
    inputType: { type: String, default: "text" },
    model: Object, 
    placeholder: String
  },
  data() { 
    return {
      selectedcurrency: JSON.parse(this.rates)[0].id+'/'+JSON.parse(this.rates)[0].name,
      currency:JSON.parse(this.rates),
      amt:0
    };
  },
  methods:{   
       DisplayCurrency(dataTag) {
          if (dataTag == 'Budget') {
            
             return true;
          }
          else {
              return false;
          }
      },
       handleChange(context) {
       console.log(context)
        this.proxy=this.amt+'/'+this.selectedcurrency;
       }
  },
  computed: {
    proxy: {
      get() {
        //console.log("get: "+this.value)
            return this.value;   
               
      },
      set(value) {
        this.context.v.$touch();       
        this.$emit("input", value);       
      },
    },
    ifInvalidClass() {
      return this.isInvalid ? "is-invalid" : "";
    },
  },
};
</script>